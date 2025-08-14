using Application.Features.TestFeature.Commands;
using Application.Interfaces;
using Application.Setting;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.CarsFeature.Commands
{
    public record DeleteCarCommand (
        Guid CarId
        ) : IRequest<ResponseHttp>
    {
        public class DeleteCarCommandNewHandler : IRequestHandler<DeleteCarCommand, ResponseHttp>
        {
            private readonly ICarsRepository carRepository;

            public DeleteCarCommandNewHandler(ICarsRepository carRepository)
            {
                this.carRepository = carRepository;
            }

            public async Task<ResponseHttp> Handle(DeleteCarCommand request, CancellationToken cancellationToken)
            {
                var Car = await this.carRepository.GetById(request.CarId);

                if (Car == null)
                {
                    return new ResponseHttp
                    {
                        Fail_Messages = "No Car found",
                        Status = StatusCodes.Status400BadRequest,
                    };
                }

                await this.carRepository.SoftDelete(request.CarId);
                await this.carRepository.SaveChange(cancellationToken);

                return new ResponseHttp
                {
                    Status = StatusCodes.Status200OK,
                };
            }
        }
    }
}
