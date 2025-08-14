using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Interfaces
{
    public interface IDematContext : IContext
    {
        public DbSet<Test> Test { get; set; }
        public DbSet<Car> Cars { get; set; }


    }
}
