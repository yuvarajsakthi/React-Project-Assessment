using AutoMapper;
using ArtMart.Application.DTOs;
using ArtMart.Domain.Entities;

namespace ArtMart.Application.Mappings
{
    public class UserMappingProfile : Profile
    {
        public UserMappingProfile()
        {
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.ProfileImage, opt => opt.MapFrom(src => src.UserImage != null ? $"data:image/jpeg;base64,{Convert.ToBase64String(src.UserImage)}" : null));
            CreateMap<CreateUserDto, User>();
            CreateMap<ArtistRegistrationDto, User>()
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => Domain.Enums.UserRole.Artist));
            CreateMap<BidderRegistrationDto, User>()
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => Domain.Enums.UserRole.Bidder));
            CreateMap<UpdateUserDto, User>();
            CreateMap<UpdateArtistProfileDto, User>()
                .ForMember(dest => dest.UserImage, opt => opt.Ignore());
            CreateMap<UpdateBidderProfileDto, User>()
                .ForMember(dest => dest.UserImage, opt => opt.Ignore());
        }
    }
}