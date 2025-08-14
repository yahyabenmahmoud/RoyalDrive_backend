using Domain.Common;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface ICarsRepository : IGenericRepository<Car>
    {
        Task<PagedList<Car>> GetAllWithTypesAsync(int? pageNumber, int? pageSize, CancellationToken cancellationToken);
    }
}
