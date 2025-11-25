using AutoMapper;
using ArtMart.Application.DTOs;
using ArtMart.Domain.Entities;

namespace ArtMart.Application.Mappings
{
    public class ArtworkMappingProfile : Profile
    {
        public ArtworkMappingProfile()
        {
            CreateMap<Artwork, ArtworkDto>()
                .ForMember(dest => dest.ArtistName, opt => opt.MapFrom(src => src.Artist.FirstName + " " + src.Artist.LastName))
                .ForMember(dest => dest.GalleryName, opt => opt.MapFrom(src => src.Artist.GalleryName))
                .ForMember(dest => dest.WinnerName, opt => opt.MapFrom(src => src.Winner != null ? src.Winner.FirstName + " " + src.Winner.LastName : null))
                .ForMember(dest => dest.ArtworkImage, opt => opt.MapFrom(src => src.ArtworkImage != null ? $"data:image/jpeg;base64,{Convert.ToBase64String(src.ArtworkImage)}" : null))
                .ForMember(dest => dest.ImageMetadata, opt => opt.MapFrom(src => src.ImageMetadata))
                .ForMember(dest => dest.AdditionalImages, opt => opt.MapFrom(src => src.AdditionalImages != null ? Convert.ToBase64String(src.AdditionalImages) : null))
                .ForMember(dest => dest.WinnerId, opt => opt.MapFrom(src => src.WinnerId))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status));

            CreateMap<CreateArtworkDto, Artwork>();
            CreateMap<CreateArtworkDto, ArtworkDto>();
            CreateMap<UpdateArtworkDto, Artwork>();
            
            CreateMap<ArtworkDto, Artwork>()
                .ForMember(dest => dest.ArtworkImage, opt => opt.MapFrom(src => ConvertImageStringToBytes(src.ArtworkImage)))
                .ForMember(dest => dest.AdditionalImages, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.AdditionalImages) ? Convert.FromBase64String(src.AdditionalImages) : null))
                .ForMember(dest => dest.Artist, opt => opt.Ignore())
                .ForMember(dest => dest.Winner, opt => opt.Ignore())
                .ForMember(dest => dest.Bids, opt => opt.Ignore())
                .ForMember(dest => dest.Transactions, opt => opt.Ignore());

            CreateMap<Artwork, ArtworkDetailsDto>()
                .ForMember(dest => dest.ArtistName, opt => opt.MapFrom(src => src.Artist.FirstName + " " + src.Artist.LastName))
                .ForMember(dest => dest.GalleryName, opt => opt.MapFrom(src => src.Artist.GalleryName))
                .ForMember(dest => dest.WinnerName, opt => opt.MapFrom(src => src.Winner != null ? src.Winner.FirstName + " " + src.Winner.LastName : null))
                .ForMember(dest => dest.ArtworkImage, opt => opt.MapFrom(src => src.ArtworkImage != null ? $"data:image/jpeg;base64,{Convert.ToBase64String(src.ArtworkImage)}" : null))
                .ForMember(dest => dest.ImageMetadata, opt => opt.MapFrom(src => src.ImageMetadata))
                .ForMember(dest => dest.AdditionalImages, opt => opt.MapFrom(src => src.AdditionalImages != null ? Convert.ToBase64String(src.AdditionalImages) : null))
                .ForMember(dest => dest.WinnerId, opt => opt.MapFrom(src => src.WinnerId))
                .ForMember(dest => dest.Bids, opt => opt.MapFrom(src => src.Bids))
                .ForMember(dest => dest.HighestBid, opt => opt.MapFrom(src => src.Bids!.OrderByDescending(b => b.BidAmount).FirstOrDefault()))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status));
        }
        
        private static byte[]? ConvertImageStringToBytes(string? imageString)
        {
            if (string.IsNullOrEmpty(imageString))
                return null;
                
            if (imageString.StartsWith("data:image"))
            {
                var base64Data = imageString.Split(',')[1];
                return Convert.FromBase64String(base64Data);
            }
            
            return Convert.FromBase64String(imageString);
        }
    }
}