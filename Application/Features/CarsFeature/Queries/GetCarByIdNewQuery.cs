using Application.Features.CarsFeature.Dtos;
using Application.Features.TestFeature.Dtos;
using Application.Features.TestFeature.Queries;
using Application.Interfaces;
using Application.Setting;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.CarsFeature.Queries
{
    public record GetCarByIdNewQuery(
        Guid CarId
        ) : IRequest<ResponseHttp>
    {
        public class GetCarByIdNewQueryHandler : IRequestHandler<GetCarByIdNewQuery, ResponseHttp> 
        {
            private readonly ICarsRepository carsRepository;
            private readonly IMapper _mapper;

            public GetCarByIdNewQueryHandler(ICarsRepository carsRepository, IMapper mapper)
            {
                this.carsRepository = carsRepository;
                _mapper = mapper;
            }
            public async Task<ResponseHttp> Handle(GetCarByIdNewQuery request, CancellationToken cancellationToken)
            {
                try
                {
                    var test = await carsRepository.GetById(request.CarId, cancellationToken);

                    if (test == null)
                        return new ResponseHttp()
                        {
                            Status = 404,
                            Fail_Messages = "Car not found !"
                        };

                    return new ResponseHttp()
                    {

                        Resultat = _mapper.Map<CarsDTO>(test),
                        Status = 200
                    };
                }
                catch (Exception ex)
                {
                    return new ResponseHttp
                    {
                        Fail_Messages = ex.Message,
                        Status = StatusCodes.Status400BadRequest,
                    };

                }

            }
        }
    }
}
