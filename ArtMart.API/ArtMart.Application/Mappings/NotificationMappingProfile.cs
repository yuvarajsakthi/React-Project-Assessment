using AutoMapper;
using ArtMart.Application.DTOs;
using ArtMart.Domain.Entities;

namespace ArtMart.Application.Mappings
{
    public class NotificationMappingProfile : Profile
    {
        public NotificationMappingProfile()
        {
            CreateMap<Bid, BidNotificationDto>()
                .ForMember(dest => dest.ArtworkId, opt => opt.MapFrom(src => src.ArtworkId))
                .ForMember(dest => dest.NewBidAmount, opt => opt.MapFrom(src => src.BidAmount))
                .ForMember(dest => dest.BidTime, opt => opt.MapFrom(src => src.BidTime));

            CreateMap<Notification, NotificationDto>()
                .ForMember(dest => dest.Message, opt => opt.MapFrom(src => src.NotificationContent));
        }
    }
}