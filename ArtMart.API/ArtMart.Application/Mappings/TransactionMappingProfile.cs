using AutoMapper;
using ArtMart.Application.DTOs;
using ArtMart.Domain.Entities;

namespace ArtMart.Application.Mappings
{
    public class TransactionMappingProfile : Profile
    {
        public TransactionMappingProfile()
        {
            CreateMap<Transaction, TransactionDto>()
                .ForMember(dest => dest.ArtworkTitle, opt => opt.MapFrom(src => src.Artwork.Title))
                .ForMember(dest => dest.BuyerName, opt => opt.MapFrom(src => src.Buyer.FirstName + " " + src.Buyer.LastName))
                .ForMember(dest => dest.SellerName, opt => opt.MapFrom(src => src.Seller.FirstName + " " + src.Seller.LastName))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
                .ForMember(dest => dest.IsPaymentConfirmed, opt => opt.MapFrom(src => src.IsPaymentConfirmed))
                .ForMember(dest => dest.IsPaymentOverdue, opt => opt.MapFrom(src => src.IsPaymentOverdue));

            CreateMap<CreateTransactionDto, Transaction>();
        }
    }
}