using ArtMart.Application.DTOs;
using ArtMart.Application.Exceptions;
using ArtMart.Application.Helpers;
using ArtMart.Application.Services.Interfaces;
using ArtMart.Application.Validators;
using ArtMart.Infrastructure.Repositories.Interfaces;
using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ValidationException = ArtMart.Application.Exceptions.ValidationException;

namespace ArtMart.Application.Services.Implementations
{
    public class ArtworkService : IArtworkService
    {
        private readonly IArtworkRepository _artworkRepository;
        private readonly IBidRepository _bidRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<ArtworkService> _logger;
        private readonly IValidator<CreateArtworkDto> _createArtworkValidator;
        private readonly IValidator<UpdateArtworkDto> _updateArtworkValidator;
        private readonly INotificationService _notificationService;
        private readonly IServiceProvider _serviceProvider;

        public ArtworkService(IArtworkRepository artworkRepository, IBidRepository bidRepository, IMapper mapper, ILogger<ArtworkService> logger, IValidator<CreateArtworkDto> createArtworkValidator, IValidator<UpdateArtworkDto> updateArtworkValidator, INotificationService notificationService, IServiceProvider serviceProvider)
        {
            _artworkRepository = artworkRepository;
            _bidRepository = bidRepository;
            _mapper = mapper;
            _logger = logger;
            _createArtworkValidator = createArtworkValidator;
            _updateArtworkValidator = updateArtworkValidator;
            _notificationService = notificationService;
            _serviceProvider = serviceProvider;
        }

        public async Task<ApiResponseDto<ArtworkDto>> CreateArtworkAsync(CreateArtworkDto dto, IdDto artistId, List<IFormFile> images)
        {
            _logger.LogInformation("Creating artwork for artist: {ArtistId}", artistId.Id);
            
            var validationResult = await _createArtworkValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.ToDictionary(e => e.PropertyName, e => new[] { e.ErrorMessage });
                _logger.LogWarning("Artwork creation validation failed: {Errors}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                throw new ValidationException(errors);
            }

            if (images == null || !images.Any())
                throw new ValidationException("Images", "At least one image is required");

            var artworkDto = _mapper.Map<ArtworkDto>(dto);
            artworkDto.ArtworkId = Guid.NewGuid();
            artworkDto.ArtistId = _mapper.Map<Guid>(artistId);
            artworkDto.CreatedAt = DateTimeHelper.UtcNow;
            artworkDto.IsActive = true;
            
            await ProcessMultipleImagesAsync(artworkDto, images);
            
            // Sanitize input for security
            artworkDto.Title = SecurityHelper.SanitizeInput(artworkDto.Title);
            if (artworkDto.Description != null)
                artworkDto.Description = SecurityHelper.SanitizeInput(artworkDto.Description);

            var artwork = _mapper.Map<Domain.Entities.Artwork>(artworkDto);
            var createdArtwork = await _artworkRepository.AddAsync(artwork);
            var createdArtworkDto = _mapper.Map<ArtworkDto>(createdArtwork);

            // Automatically create artwork uploaded notification
            await _notificationService.CreateNotificationAsync(artistId, _mapper.Map<StringDto>($"Your artwork '{createdArtworkDto.Title}' has been uploaded successfully."));

            _logger.LogInformation("Artwork created successfully with ID: {ArtworkId}", createdArtworkDto.ArtworkId);
            
            return ApiResponseDto<ArtworkDto>.SuccessResponse(createdArtworkDto, "Artwork created successfully");
        }

        public async Task<ApiResponseDto<ArtworkDto>> UpdateArtworkAsync(IdDto artworkId, UpdateArtworkDto dto, IdDto artistId, List<IFormFile>? images = null)
        {
            var validationResult = await _updateArtworkValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.ToDictionary(e => e.PropertyName, e => new[] { e.ErrorMessage });
                _logger.LogWarning("Artwork update validation failed: {Errors}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                throw new ValidationException(errors);
            }

            var artworkIdGuid = _mapper.Map<Guid>(artworkId);
            var artistIdGuid = _mapper.Map<Guid>(artistId);
            
            var artwork = await _artworkRepository.GetByIdAsync(artworkIdGuid);
            if (artwork == null)
                throw new ArtworkNotFoundException(artworkIdGuid);

            var artworkDto = _mapper.Map<ArtworkDto>(artwork);
            if (artworkDto.ArtistId != artistIdGuid)
                throw new UnauthorizedException("Unauthorized to update this artwork");

            if (artworkDto.BidCount > 0)
                throw new ConflictException("Cannot update artwork with existing bids");

            if (images != null && images.Any())
            {
                await ProcessMultipleImagesAsync(artworkDto, images);
            }

            _mapper.Map(dto, artworkDto);
            artworkDto.Title = SecurityHelper.SanitizeInput(artworkDto.Title);
            if (artworkDto.Description != null)
                artworkDto.Description = SecurityHelper.SanitizeInput(artworkDto.Description);
            
            var updatedEntity = _mapper.Map<Domain.Entities.Artwork>(artworkDto);
            var updatedArtwork = await _artworkRepository.UpdateAsync(updatedEntity);
            var updatedArtworkDto = _mapper.Map<ArtworkDto>(updatedArtwork);

            // Automatically create artwork updated notification
            await _notificationService.CreateNotificationAsync(artistId, _mapper.Map<StringDto>($"Your artwork '{updatedArtworkDto.Title}' has been updated successfully."));

            return ApiResponseDto<ArtworkDto>.SuccessResponse(updatedArtworkDto, "Artwork updated successfully");
        }

        public async Task<ApiResponseDto<BoolDto>> DeleteArtworkAsync(IdDto artworkId, IdDto artistId)
        {
            var artworkIdGuid = _mapper.Map<Guid>(artworkId);
            var artistIdGuid = _mapper.Map<Guid>(artistId);
            
            var artwork = await _artworkRepository.GetByIdAsync(artworkIdGuid);
            if (artwork == null)
                throw new ArtworkNotFoundException(artworkIdGuid);

            var artworkDto = _mapper.Map<ArtworkDto>(artwork);
            if (artworkDto.ArtistId != artistIdGuid)
                throw new UnauthorizedException("Unauthorized to delete this artwork");

            if (artworkDto.BidCount > 0)
                throw new ConflictException("Cannot delete artwork with existing bids");

            await _artworkRepository.DeleteAsync(artworkIdGuid);
            return ApiResponseDto<BoolDto>.SuccessResponse(_mapper.Map<BoolDto>(true), "Artwork deleted successfully");
        }

        public async Task<ApiResponseDto<ArtworkDetailsDto>> GetArtworkByIdAsync(IdDto artworkId)
        {
            var artworkIdGuid = _mapper.Map<Guid>(artworkId);
            var artwork = await _artworkRepository.GetArtworkWithBidsAsync(artworkIdGuid);
            if (artwork == null)
                throw new ArtworkNotFoundException(artworkIdGuid);

            var artworkDto = _mapper.Map<ArtworkDetailsDto>(artwork);
            return ApiResponseDto<ArtworkDetailsDto>.SuccessResponse(artworkDto);
        }

        public async Task<ApiResponseDto<List<ArtworkDto>>> GetActiveArtworksAsync()
        {
            var artworks = await _artworkRepository.GetActiveArtworksAsync();
            var artworkDtos = _mapper.Map<List<ArtworkDto>>(artworks);
            return ApiResponseDto<List<ArtworkDto>>.SuccessResponse(artworkDtos);
        }

        public async Task<ApiResponseDto<List<ArtworkDto>>> GetUpcomingArtworksAsync()
        {
            var artworks = await _artworkRepository.GetUpcomingArtworksAsync();
            var artworkDtos = _mapper.Map<List<ArtworkDto>>(artworks);
            return ApiResponseDto<List<ArtworkDto>>.SuccessResponse(artworkDtos);
        }

        public async Task<ApiResponseDto<List<ArtworkDto>>> GetArtistArtworksAsync(IdDto artistId)
        {
            var artistIdGuid = _mapper.Map<Guid>(artistId);
            var artworks = await _artworkRepository.GetArtistArtworksAsync(artistIdGuid);
            var artworkDtos = _mapper.Map<List<ArtworkDto>>(artworks);
            return ApiResponseDto<List<ArtworkDto>>.SuccessResponse(artworkDtos);
        }

        public async Task<ApiResponseDto<List<ArtworkDto>>> GetCompletedArtworksAsync()
        {
            var artworks = await _artworkRepository.GetCompletedArtworksAsync();
            var artworkDtos = _mapper.Map<List<ArtworkDto>>(artworks);
            return ApiResponseDto<List<ArtworkDto>>.SuccessResponse(artworkDtos);
        }

        public async Task<ApiResponseDto<BoolDto>> EndAuctionAsync(IdDto artworkId, IdDto? artistId = null)
        {
            var artworkIdGuid = _mapper.Map<Guid>(artworkId);
            var artwork = await _artworkRepository.GetArtworkWithBidsAsync(artworkIdGuid);
            if (artwork == null)
                throw new ArtworkNotFoundException(artworkIdGuid);

            if (artistId != null && artwork.ArtistId != _mapper.Map<Guid>(artistId))
                throw new UnauthorizedException("Unauthorized to end this auction");

            if (!artwork.IsActive)
                throw new ConflictException("Auction already ended");

            var highestBid = await _bidRepository.GetHighestBidAsync(artworkIdGuid);
            if (highestBid != null)
            {
                artwork.WinnerId = highestBid.BidderId;
                artwork.CurrentBid = highestBid.BidAmount;
                highestBid.IsWinningBid = true;
                await _bidRepository.UpdateAsync(highestBid);
            }

            artwork.IsActive = false;
            artwork.Status = ArtMart.Domain.Enums.AuctionStatus.Ended;
            artwork.AuctionEndTime = DateTimeHelper.UtcNow;
            await _artworkRepository.UpdateAsync(artwork);

            return ApiResponseDto<BoolDto>.SuccessResponse(_mapper.Map<BoolDto>(true), "Auction ended successfully");
        }

        public async Task<ApiResponseDto<List<ArtworkImageDto>>> GetArtworkImagesAsync(IdDto artworkId)
        {
            var artworkIdGuid = _mapper.Map<Guid>(artworkId);
            var artwork = await _artworkRepository.GetByIdAsync(artworkIdGuid);
            if (artwork == null)
                throw new ArtworkNotFoundException(artworkIdGuid);

            var images = new List<ArtworkImageDto>();
            
            if (artwork.ArtworkImage != null)
            {
                images.Add(new ArtworkImageDto
                {
                    Order = 0,
                    IsPrimary = true,
                    ImageType = "jpg",
                    ImageUrl = $"/api/artwork/image/{artworkIdGuid}"
                });
            }

            if (!string.IsNullOrEmpty(artwork.ImageMetadata))
            {
                var metadata = System.Text.Json.JsonSerializer.Deserialize<List<ImageMetadataDto>>(artwork.ImageMetadata);
                if (metadata != null)
                {
                    foreach (var meta in metadata.Where(m => !m.IsPrimary))
                    {
                        images.Add(new ArtworkImageDto
                        {
                            Order = meta.Order,
                            IsPrimary = meta.IsPrimary,
                            ImageType = meta.Type,
                            ImageUrl = $"/api/artwork/image/{artworkIdGuid}/{meta.Order}"
                        });
                    }
                }
            }

            return ApiResponseDto<List<ArtworkImageDto>>.SuccessResponse(images);
        }





        private async Task ProcessMultipleImagesAsync(ArtworkDto artworkDto, List<IFormFile> images)
        {
            var metadata = new List<ImageMetadataDto>();
            var additionalImagesData = new List<byte>();
            
            for (int i = 0; i < images.Count; i++)
            {
                var image = images[i];
                var imageValidation = ImageValidator.ValidateImage(image);
                if (!imageValidation.IsValid)
                    throw new ArgumentException($"Image {i + 1} validation failed: {imageValidation.ErrorMessage}");

                var imageBytes = await ImageValidator.ConvertToByteArrayAsync(image);
                var fileExtension = Path.GetExtension(image.FileName)?.TrimStart('.') ?? "jpg";

                if (i == 0)
                {
                    artworkDto.ArtworkImage = Convert.ToBase64String(imageBytes);
                    metadata.Add(new ImageMetadataDto
                    {
                        Order = 0,
                        IsPrimary = true,
                        Type = fileExtension,
                        StartByte = 0,
                        Length = imageBytes.Length
                    });
                }
                else
                {
                    var startByte = additionalImagesData.Count;
                    additionalImagesData.AddRange(imageBytes);
                    
                    metadata.Add(new ImageMetadataDto
                    {
                        Order = i,
                        IsPrimary = false,
                        Type = fileExtension,
                        StartByte = startByte,
                        Length = imageBytes.Length
                    });
                }
            }

            artworkDto.ImageMetadata = System.Text.Json.JsonSerializer.Serialize(metadata);
            artworkDto.AdditionalImages = additionalImagesData.Count > 0 ? Convert.ToBase64String(additionalImagesData.ToArray()) : null;
        }

        public async Task<ApiResponseDto<BoolDto>> MarkWinnerNotifiedAsync(IdDto artworkId)
        {
            var artworkIdGuid = _mapper.Map<Guid>(artworkId);
            var artwork = await _artworkRepository.GetByIdAsync(artworkIdGuid);
            if (artwork == null)
                throw new ArtworkNotFoundException(artworkIdGuid);

            artwork.WinnerNotified = true;
            await _artworkRepository.UpdateAsync(artwork);
            
            return ApiResponseDto<BoolDto>.SuccessResponse(_mapper.Map<BoolDto>(true), "Winner notification marked");
        }


    }
}