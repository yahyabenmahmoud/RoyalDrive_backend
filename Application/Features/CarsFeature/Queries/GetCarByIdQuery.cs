using Application.Features.TestFeature.Queries;
using Application.Interfaces;
using Application.Setting;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.CarsFeature.Queries
{
    public class GetCarByIdQuery : IRequest<ResponseHttp>
    {
        public Guid Id { get; set; }
        public GetCarByIdQuery(Guid id)
        {
            Id = id;
        }
        public class GetNavigatorByIdQueryHandler : IRequestHandler<GetCarByIdQuery, ResponseHttp>
        {
            private readonly IDematContext _trackingContext;

            public GetNavigatorByIdQueryHandler(IDematContext trackingContext)
            {
                _trackingContext = trackingContext;
            }
            public async Task<ResponseHttp> Handle(GetCarByIdQuery request, CancellationToken cancellationToken)
            {
                var naviagtor = await _trackingContext.Cars
                    .Where(x => x.Id == request.Id)
                    .SingleOrDefaultAsync(cancellationToken);
                if (naviagtor == null)
                    return new ResponseHttp()
                    {
                        Resultat = "Not Found",
                        Status = 404,
                        Fail_Messages = "NoT Exist a Car with this Id"
                    };
                return new ResponseHttp()
                {
                    Resultat = naviagtor,
                    Status = 200,
                    Fail_Messages = "None"
                };
            }
        }
    }
}
