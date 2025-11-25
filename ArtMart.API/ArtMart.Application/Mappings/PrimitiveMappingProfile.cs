using AutoMapper;
using ArtMart.Application.DTOs;

namespace ArtMart.Application.Mappings
{
    public class PrimitiveMappingProfile : Profile
    {
        public PrimitiveMappingProfile()
        {
            // Primitive type mappings
            CreateMap<Guid, IdDto>().ConvertUsing(src => new IdDto { Id = src });
            CreateMap<IdDto, Guid>().ConvertUsing(src => src.Id);
            
            CreateMap<string, StringDto>().ConvertUsing(src => new StringDto { Value = src });
            CreateMap<StringDto, string>().ConvertUsing(src => src.Value);
            
            CreateMap<bool, BoolDto>().ConvertUsing(src => new BoolDto { Value = src });
            CreateMap<BoolDto, bool>().ConvertUsing(src => src.Value);
            
            CreateMap<decimal, DecimalDto>().ConvertUsing(src => new DecimalDto { Value = src });
            CreateMap<DecimalDto, decimal>().ConvertUsing(src => src.Value);
        }
    }
}