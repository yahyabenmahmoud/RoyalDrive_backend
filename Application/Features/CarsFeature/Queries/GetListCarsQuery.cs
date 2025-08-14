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
    public class GetListCarsQuery : IRequest<ResponseHttp>
    {
        public class GetListCarsQueryHandler : IRequestHandler<GetListCarsQuery, ResponseHttp> 
        {
            private readonly IDematContext _dematContext;

            public GetListCarsQueryHandler(IDematContext dematContext)
            {
                _dematContext = dematContext;
            }
            public async Task<ResponseHttp> Handle(GetListCarsQuery request, CancellationToken cancellationToken)
            {
                var tests = await _dematContext.Cars.Where(x => x.IsDeleted == false).ToListAsync(cancellationToken);
                return new ResponseHttp
                {
                    Status = 200,
                    Fail_Messages = "None",
                    Resultat = new
                    {
                        Tests = tests
                    }
                };
            }
        }
    }
}
