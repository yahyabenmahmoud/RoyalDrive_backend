using Application.Features.CarsFeature.Dtos;
using Application.Interfaces;
using Application.Setting;
using AutoMapper;
using Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Application.Features.CarsFeature.Queries
{
    public record GetAllCarsQuery(int? pageNumber, int? pageSize) : IRequest<ResponseHttp>
    {
        public class GetAllCarsNewQueryHandler : IRequestHandler<GetAllCarsQuery, ResponseHttp>
        {
            private readonly ICarsRepository carsRepository;
            private readonly IMapper _mapper;

            public GetAllCarsNewQueryHandler(ICarsRepository carsRepository, IMapper mapper)
            {
                this.carsRepository = carsRepository;
                _mapper = mapper;
            }

            public async Task<ResponseHttp> Handle(GetAllCarsQuery request, CancellationToken cancellationToken)
            {
                var Car = await this.carsRepository.GetAllWithTypesAsync(request.pageNumber, request.pageSize, cancellationToken);
                if (Car == null)
                    return new ResponseHttp
                    {
                        Fail_Messages = "No car found !",
                        Status = StatusCodes.Status400BadRequest,
                    };
                var customersToReturn = _mapper.Map<PagedList<CarsDTO>>(Car);
                return new ResponseHttp
                {
                    Status = 200,
                    Resultat = customersToReturn
                };
            }
        }
    }
}
