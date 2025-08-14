using Application.Features.CarsFeature.Dtos;
using Application.Interfaces;
using Application.Setting;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Application.Features.CarsFeature.Commands
{
    public record UpdateCarCommand(
        [Required] Guid Id,
        [Required] string Brand,
        [Required] string Model,
        [Required] string Description,
        [Range(1900, 2030)] int Year,
        [Range(0.01, double.MaxValue)] decimal Price,
        [Range(0, int.MaxValue)] int Stock,
        [Required] string Color,
        [Required] string Image,
        bool Availability,
        [Required] string Gallery ): IRequest<ResponseHttp>
    {
        public class UpdateCarCommandNewHandler : IRequestHandler<UpdateCarCommand, ResponseHttp>
        {
            private readonly ICarsRepository carsRepository;
            private readonly IMapper mapper;

            public UpdateCarCommandNewHandler(ICarsRepository carsRepository, IMapper mapper)
            {
                this.carsRepository = carsRepository;
                this.mapper = mapper;
            }

            public async Task<ResponseHttp> Handle(UpdateCarCommand request, CancellationToken cancellationToken)
            {
                Car Car = await carsRepository.GetById(request.Id, cancellationToken);
                Console.WriteLine($"CarId: '{request.Id}'");

                if (Car == null)
                {
                    return new ResponseHttp
                    {
                        Resultat = this.mapper.Map<CarsDTO>(Car),
                        Fail_Messages = "Car with this Id not found.",
                        Status = StatusCodes.Status400BadRequest,
                    };
                }
                else
                {
                    Car.Id = request.Id;
                    Car.Brand = request.Brand;
                    Car.Model = request.Model;
                    Car.Description = request.Description;
                    Car.Year = request.Year;
                    Car.Price = request.Price;
                    Car.Stock = request.Stock;
                    Car.Color = request.Color;
                    Car.Image = request.Image;
                    Car.Availability = request.Availability;
                    Car.Gallery = request.Gallery;
                    await this.carsRepository.Update(Car);
                    await this.carsRepository.SaveChange(cancellationToken);

                    var customerToReturn = mapper.Map<CarsDTO>(Car);
                    return new ResponseHttp
                    {
                        Resultat = customerToReturn,
                        Status = StatusCodes.Status200OK,
                    };

                }

            }
        }
    }
}
