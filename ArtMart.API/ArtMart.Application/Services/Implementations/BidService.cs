using ArtMart.Application.DTOs;
using ArtMart.Application.Exceptions;
using ArtMart.Application.Helpers;
using ArtMart.Application.Hubs;
using ArtMart.Application.Services.Interfaces;
using ArtMart.Infrastructure.Repositories.Interfaces;
using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ArtMart.Application.Services.Implementations
{
    public class BidService : IBidService
    {
        private readonly IBidRepository _bidRepository;
        private readonly IArtworkRepository _artworkRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<BidService> _logger;
        private readonly IValidator<CreateBidDto> _createBidValidator;
        private readonly IHubContext<AuctionHub> _hubContext;
        private readonly IServiceProvider _serviceProvider;
        private readonly INotificationService _notificationService;

        public BidService(IBidRepository bidRepository, IArtworkRepository artworkRepository, IMapper mapper, ILogger<BidService> logger, IValidator<CreateBidDto> createBidValidator, IHubContext<AuctionHub> hubContext, IServiceProvider serviceProvider, INotificationService notificationService)
        {
            _bidRepository = bidRepository;
            _artworkRepository = artworkRepository;
            _mapper = mapper;
            _logger = logger;
            _createBidValidator = createBidValidator;
            _hubContext = hubContext;
            _serviceProvider = serviceProvider;
            _notificationService = notificationService;
        }

        public async Task<ApiResponseDto<BidDto>> PlaceBidAsync(CreateBidDto dto, IdDto bidderId)
        {
            var bidderIdGuid = _mapper.Map<Guid>(bidderId);
            _logger.LogInformation("Placing bid for artwork: {ArtworkId} by bidder: {BidderId} amount: {Amount}", dto.ArtworkId, bidderIdGuid, dto.BidAmount);
            
            var validationResult = await _createBidValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.ToDictionary(e => e.PropertyName, e => new[] { e.ErrorMessage });
                _logger.LogWarning("Bid validation failed: {Errors}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                throw new BidValidationException(string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
            }
            
            // Validate bid business rules
            var businessValidationResult = await ValidateBidAsync(_mapper.Map<IdDto>(dto.ArtworkId), _mapper.Map<DecimalDto>(dto.BidAmount));
            if (businessValidationResult.Data?.Value != true)
            {
                _logger.LogWarning("Bid validation failed for artwork: {ArtworkId} - {Message}", dto.ArtworkId, businessValidationResult.Message);
                throw new BidValidationException(businessValidationResult.Message);
            }

            var artworkEntity = await _artworkRepository.GetByIdAsync(dto.ArtworkId);
            if (artworkEntity == null)
            {
                _logger.LogWarning("Artwork not found for bid: {ArtworkId}", dto.ArtworkId);
                throw new ArtworkNotFoundException(dto.ArtworkId);
            }
            
            var artworkDto = _mapper.Map<ArtworkDto>(artworkEntity);
            if (artworkDto.ArtistId == bidderIdGuid)
            {
                _logger.LogWarning("Artist attempted to bid on own artwork: {ArtworkId}", dto.ArtworkId);
                throw new BidValidationException("Artists cannot bid on their own artworks");
            }

            // Get previous highest bid for outbid notifications
            var previousHighestBid = await _bidRepository.GetHighestBidAsync(dto.ArtworkId);
            var previousBidder = previousHighestBid != null ? await GetBidderAsync(previousHighestBid.BidderId) : null;

            var bidDto = _mapper.Map<BidDto>(dto);
            bidDto.BidId = Guid.NewGuid();
            bidDto.BidderId = bidderIdGuid;
            bidDto.BidTime = DateTimeHelper.UtcNow;

            var bidEntity = _mapper.Map<Domain.Entities.Bid>(bidDto);
            var createdBid = await _bidRepository.AddAsync(bidEntity);
            var createdBidDto = _mapper.Map<BidDto>(createdBid);

            // Update artwork current bid and bid count
            artworkEntity.CurrentBid = dto.BidAmount;
            artworkEntity.BidCount++;
            await _artworkRepository.UpdateAsync(artworkEntity);

            // Get current bidder info
            var currentBidder = await GetBidderAsync(bidderIdGuid);
            
            // Send real-time bid update via SignalR
            var bidUpdate = new AuctionUpdateDto
            {
                ArtworkId = dto.ArtworkId,
                ArtworkTitle = artworkDto.Title,
                CurrentBid = dto.BidAmount,
                BidCount = artworkEntity.BidCount,
                LastBidTime = createdBidDto.BidTime,
                LastBidderName = currentBidder?.FullName ?? "Anonymous",
                IsActive = artworkDto.IsActive,
                TimeRemaining = artworkDto.AuctionEndTime - DateTimeHelper.UtcNow,
                PreviousBid = previousHighestBid?.BidAmount,
                PreviousBidderName = previousBidder?.FullName
            };
            
            _logger.LogInformation("Sending SignalR bid update for artwork {ArtworkId}: CurrentBid={CurrentBid}, BidCount={BidCount}", dto.ArtworkId, dto.BidAmount, artworkEntity.BidCount);
            
            // Send live update to all auction watchers
            try
            {
                await _hubContext.Clients.Group($"auction_{dto.ArtworkId}").SendAsync("LiveBidUpdate", bidUpdate);
                _logger.LogInformation("SignalR bid update sent successfully for artwork {ArtworkId}", dto.ArtworkId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send SignalR bid update for artwork {ArtworkId}", dto.ArtworkId);
            }
            
            // Send outbid notification to previous highest bidder (only if different from current bidder)
            if (previousHighestBid != null && previousBidder != null && previousHighestBid.BidderId != bidderIdGuid)
            {
                var outbidNotification = new OutbidNotificationDto
                {
                    ArtworkId = dto.ArtworkId,
                    ArtworkTitle = artworkDto.Title,
                    YourBid = previousHighestBid.BidAmount,
                    NewHighestBid = dto.BidAmount,
                    NewBidderName = currentBidder?.FullName ?? "Anonymous",
                    BidTime = createdBidDto.BidTime,
                    Message = $"You've been outbid on '{artworkDto.Title}'! New highest bid: ₹{dto.BidAmount:F2}"
                };
                
                await _hubContext.Clients.Group($"user_{previousHighestBid.BidderId}").SendAsync("YouWereOutbid", outbidNotification);
                
                // Send outbid email notification
                try
                {
                    var emailService = GetEmailService();
                    var outbidEmailDto = new OutbidNotificationEmailDto
                    {
                        BidderEmail = previousBidder.Email,
                        BidderName = previousBidder.FullName,
                        ArtworkTitle = artworkDto.Title,
                        YourBid = previousHighestBid.BidAmount,
                        NewHighestBid = dto.BidAmount,
                        NewBidderName = currentBidder?.FullName ?? "Anonymous",
                        BidTime = createdBidDto.BidTime,
                        ArtworkId = dto.ArtworkId
                    };
                    await emailService.SendOutbidNotificationEmailAsync(outbidEmailDto);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send outbid email notification to {BidderEmail}", previousBidder.Email);
                }
            }

            // Send email notification to artist about new bid
            try
            {
                var artist = await GetArtistAsync(artworkDto.ArtistId);
                if (artist != null)
                {
                    var emailService = GetEmailService();
                    var bidNotificationDto = new BidNotificationEmailDto
                    {
                        ArtistEmail = artist.Email,
                        ArtistName = artist.FullName,
                        ArtworkTitle = artworkDto.Title,
                        BidderName = currentBidder?.FullName ?? "Anonymous",
                        NewBidAmount = dto.BidAmount,
                        TotalBids = artworkEntity.BidCount,
                        BidTime = createdBidDto.BidTime
                    };
                    await emailService.SendBidNotificationEmailAsync(bidNotificationDto);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send bid notification email to artist for artwork {ArtworkId}", dto.ArtworkId);
            }

            // Create simple notification
            try
            {
                await _notificationService.CreateNotificationAsync(bidderId, _mapper.Map<StringDto>($"Your bid of ₹{dto.BidAmount:F2} on '{artworkDto.Title}' has been placed successfully. Total bids: {artworkEntity.BidCount}"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create notification for artwork {ArtworkId}", dto.ArtworkId);
            }

            _logger.LogInformation("Bid placed successfully with ID: {BidId}", createdBidDto.BidId);
            
            return ApiResponseDto<BidDto>.SuccessResponse(createdBidDto, "Bid placed successfully");
        }

        public async Task<ApiResponseDto<List<BidDto>>> GetArtworkBidsAsync(IdDto artworkId)
        {
            var artworkIdGuid = _mapper.Map<Guid>(artworkId);
            var bids = await _bidRepository.GetAllAsync();
            var artworkBids = bids.Where(b => b.ArtworkId == artworkIdGuid)
                                 .OrderByDescending(b => b.BidAmount)
                                 .ToList();
            
            var bidDtos = _mapper.Map<List<BidDto>>(artworkBids);
            return ApiResponseDto<List<BidDto>>.SuccessResponse(bidDtos);
        }

        public async Task<ApiResponseDto<List<BidDto>>> GetUserBidsAsync(IdDto userId)
        {
            var userIdGuid = _mapper.Map<Guid>(userId);
            var userBids = await _bidRepository.GetUserBidsWithArtworkAsync(userIdGuid);
            
            var bidDtos = _mapper.Map<List<BidDto>>(userBids);
            
            // Update isWinningBid status for each bid
            foreach (var bidDto in bidDtos)
            {
                var highestBid = await _bidRepository.GetHighestBidAsync(bidDto.ArtworkId);
                bidDto.IsWinningBid = highestBid != null && highestBid.BidderId == userIdGuid && highestBid.BidAmount == bidDto.BidAmount;
            }
            
            return ApiResponseDto<List<BidDto>>.SuccessResponse(bidDtos);
        }

        public async Task<ApiResponseDto<BidDto>> GetHighestBidAsync(IdDto artworkId)
        {
            var artworkIdGuid = _mapper.Map<Guid>(artworkId);
            var highestBid = await _bidRepository.GetHighestBidAsync(artworkIdGuid);
            if (highestBid == null)
                throw new NotFoundException("Bid", artworkIdGuid);

            var bidDto = _mapper.Map<BidDto>(highestBid);
            return ApiResponseDto<BidDto>.SuccessResponse(bidDto);
        }

        public async Task<ApiResponseDto<BoolDto>> ValidateBidAsync(IdDto artworkId, DecimalDto bidAmount)
        {
            var artworkIdGuid = _mapper.Map<Guid>(artworkId);
            var bidAmountValue = _mapper.Map<decimal>(bidAmount);
            
            var artworkEntity = await _artworkRepository.GetByIdAsync(artworkIdGuid);
            if (artworkEntity == null)
                throw new ArtworkNotFoundException(artworkIdGuid);

            var artworkDto = _mapper.Map<ArtworkDto>(artworkEntity);
            if (!artworkDto.IsActive)
                throw new BidValidationException("Auction is not active");

            if (!AuctionHelper.IsAuctionActive(artworkDto.AuctionStartTime, artworkDto.AuctionEndTime))
            {
                if (DateTimeHelper.IsExpired(artworkDto.AuctionEndTime))
                    throw new BidValidationException("Auction has ended");
                
                if (!DateTimeHelper.HasStarted(artworkDto.AuctionStartTime))
                    throw new BidValidationException("Auction has not started yet");
            }

            // Validate that bid amount can only increase
            if (!AuctionHelper.IsValidIncreasingBid(bidAmountValue, artworkDto.CurrentBid, artworkDto.StartingPrice))
            {
                if (artworkDto.CurrentBid == null || artworkDto.CurrentBid == 0)
                {
                    throw new BidValidationException($"Bid must be at least ₹{artworkDto.StartingPrice:F2} (starting price)");
                }
                else
                {
                    throw new BidValidationException($"Bid must be higher than current bid of ₹{artworkDto.CurrentBid:F2}");
                }
            }
            
            // Additional validation for minimum increment
            if (!AuctionHelper.IsValidBidAmount(bidAmountValue, artworkDto.CurrentBid ?? 0, artworkDto.StartingPrice))
            {
                var minimumBid = AuctionHelper.CalculateMinimumBid(artworkDto.CurrentBid ?? 0, artworkDto.StartingPrice);
                throw new BidValidationException($"Bid must be at least ₹{minimumBid:F2} (minimum increment required)");
            }

            return ApiResponseDto<BoolDto>.SuccessResponse(_mapper.Map<BoolDto>(true), "Bid is valid");
        }

        private async Task<UserDto?> GetBidderAsync(Guid bidderId)
        {
            var userRepository = _serviceProvider.GetRequiredService<IUserRepository>();
            var user = await userRepository.GetByIdAsync(bidderId);
            return user != null ? _mapper.Map<UserDto>(user) : null;
        }

        private async Task<UserDto?> GetArtistAsync(Guid artistId)
        {
            var userRepository = _serviceProvider.GetRequiredService<IUserRepository>();
            var user = await userRepository.GetByIdAsync(artistId);
            return user != null ? _mapper.Map<UserDto>(user) : null;
        }

        private IEmailService GetEmailService()
        {
            return _serviceProvider.GetRequiredService<IEmailService>();
        }

        private INotificationService GetNotificationService()
        {
            return _serviceProvider.GetRequiredService<INotificationService>();
        }

        public async Task<ApiResponseDto<AuctionUpdateDto>> GetAuctionStateAsync(IdDto artworkId)
        {
            var artworkIdGuid = _mapper.Map<Guid>(artworkId);
            var artworkEntity = await _artworkRepository.GetByIdAsync(artworkIdGuid);
            if (artworkEntity == null)
                throw new ArtworkNotFoundException(artworkIdGuid);

            var artworkDto = _mapper.Map<ArtworkDto>(artworkEntity);
            var highestBid = await _bidRepository.GetHighestBidAsync(artworkIdGuid);
            var highestBidder = highestBid != null ? await GetBidderAsync(highestBid.BidderId) : null;

            var auctionState = new AuctionUpdateDto
            {
                ArtworkId = artworkDto.ArtworkId,
                ArtworkTitle = artworkDto.Title,
                CurrentBid = artworkDto.CurrentBid,
                BidCount = artworkDto.BidCount,
                LastBidTime = highestBid?.BidTime,
                LastBidderName = highestBidder?.FullName,
                IsActive = artworkDto.IsActive,
                TimeRemaining = artworkDto.AuctionEndTime - DateTimeHelper.UtcNow
            };

            return ApiResponseDto<AuctionUpdateDto>.SuccessResponse(auctionState);
        }

        public async Task<ApiResponseDto<BoolDto>> WithdrawBidAsync(IdDto bidId, IdDto userId)
        {
            var bidIdGuid = _mapper.Map<Guid>(bidId);
            var userIdGuid = _mapper.Map<Guid>(userId);
            
            var bidEntity = await _bidRepository.GetByIdAsync(bidIdGuid);
            if (bidEntity == null)
                throw new NotFoundException("Bid", bidIdGuid);

            var bidDto = _mapper.Map<BidDto>(bidEntity);
            if (bidDto.BidderId != userIdGuid)
                throw new UnauthorizedException("You can only withdraw your own bids");

            var artworkEntity = await _artworkRepository.GetByIdAsync(bidDto.ArtworkId);
            if (artworkEntity == null)
                throw new ArtworkNotFoundException(bidDto.ArtworkId);

            var artworkDto = _mapper.Map<ArtworkDto>(artworkEntity);
            if (!artworkDto.IsActive || DateTimeHelper.IsExpired(artworkDto.AuctionEndTime))
                throw new BidValidationException("Cannot withdraw bid from inactive or ended auction");

            await _bidRepository.DeleteAsync(bidIdGuid);
            return ApiResponseDto<BoolDto>.SuccessResponse(_mapper.Map<BoolDto>(true), "Bid withdrawn successfully");
        }

        public async Task<ApiResponseDto<List<BidDto>>> GetWinningBidsAsync(IdDto userId)
        {
            var userIdGuid = _mapper.Map<Guid>(userId);
            var bids = await _bidRepository.GetAllAsync();
            var winningBids = bids.Where(b => b.BidderId == userIdGuid && b.IsWinningBid)
                                 .OrderByDescending(b => b.BidTime)
                                 .ToList();
            
            var bidDtos = _mapper.Map<List<BidDto>>(winningBids);
            return ApiResponseDto<List<BidDto>>.SuccessResponse(bidDtos);
        }
    }
}