using AutoMapper;
using ArtMart.Application.DTOs;
using ArtMart.Domain.Entities;

namespace ArtMart.Application.Mappings
{
    public class BidMappingProfile : Profile
    {
        public BidMappingProfile()
        {
            CreateMap<Bid, BidDto>()
                .ForMember(dest => dest.ArtworkTitle, opt => opt.MapFrom(src => src.Artwork.Title))
                .ForMember(dest => dest.BidderName, opt => opt.MapFrom(src => src.Bidder.FirstName + " " + src.Bidder.LastName))
                .ForMember(dest => dest.AuctionEndTime, opt => opt.MapFrom(src => src.Artwork.AuctionEndTime));

            CreateMap<CreateBidDto, Bid>();
            CreateMap<CreateBidDto, BidDto>();
            CreateMap<BidDto, Bid>();
        }
    }
}