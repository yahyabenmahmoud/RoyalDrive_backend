    using Application.Features.CarsFeature.Dtos;
using Application.Interfaces;
using Application.Setting;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Application.Features.CarsFeature.Commands
{
    public record AddCarCommand(
        string Brand,
        string Model,
        string Description,
        int Year,
        decimal Price,
        int Stock,
        string Color,
        string Image,
        bool Availability,
        string Gallery


        ) : IRequest<ResponseHttp>
    {

        public class AddCarCommandHandler : IRequestHandler<AddCarCommand, ResponseHttp>
        {
            private readonly ICarsRepository carsRepository;
            private readonly IMapper _mapper;

            public AddCarCommandHandler(ICarsRepository carsRepository, IMapper mapper)
            {
                this.carsRepository = carsRepository;
                _mapper = mapper;
            }

            public async Task<ResponseHttp> Handle(AddCarCommand request, CancellationToken cancellationToken)
            {
                try
                {
                    var Car = _mapper.Map<Car>(request);

                    Car = await this.carsRepository.Post(Car);
                    await this.carsRepository.SaveChange(cancellationToken);

                    return new ResponseHttp()
                    {
                        Resultat = _mapper.Map<CarsDTO>(Car),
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
