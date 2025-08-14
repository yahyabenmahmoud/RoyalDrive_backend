using Application.Features.CarsFeature.Commands;
using Application.Features.CarsFeature.Dtos;
using AutoMapper;
using Domain.Common;
using Domain.Entities;

namespace Application.Mappings
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            // Commandsè
            CreateMap<AddCarCommand, Car>();

            // Custom mapping for PagedList
            CreateMap<PagedList<Car>, PagedList<CarsDTO>>()
                .ConstructUsing((src, context) => new PagedList<CarsDTO>(
                    context.Mapper.Map<IEnumerable<CarsDTO>>(src.Items),
                    src.TotalCount,
                    src.CurrentPage,
                    src.PageSize))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items))
                .ForMember(dest => dest.CurrentPage, opt => opt.MapFrom(src => src.CurrentPage))
                .ForMember(dest => dest.TotalPages, opt => opt.MapFrom(src => src.TotalPages))
                .ForMember(dest => dest.PageSize, opt => opt.MapFrom(src => src.PageSize))
                .ForMember(dest => dest.TotalCount, opt => opt.MapFrom(src => src.TotalCount))
                .ForMember(dest => dest.HasPrevious, opt => opt.MapFrom(src => src.HasPrevious))
                .ForMember(dest => dest.HasNext, opt => opt.MapFrom(src => src.HasNext));

            //Dto
            CreateMap<Car, CarsDTO>().ReverseMap();
        }
    }
}