using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeeStudioAPI.Database.DTOs;
using TeeStudioAPI.Database.Models;

namespace TeeStudioAPI.Shared.AutoMapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Product
            CreateMap<Product, ProductDto>().ReverseMap();
            // ProductVariant
            CreateMap<ProductVariant, ProductVariantDto>().ReverseMap();
            // UserDesign
            CreateMap<UserDesign, UserDesignDto>().ReverseMap();
            // UserDesignElement
            CreateMap<UserDesignElement, UserDesignElementDto>().ReverseMap();
        }
    }
}
