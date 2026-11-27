using KooliProjekt.Application.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Car
{
    public class ListCarsQuery : IRequest<List<Data.Car>>
    {
    }

    public class ListCarsQueryHandler : IRequestHandler<ListCarsQuery, List<Data.Car>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListCarsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Data.Car>> Handle(ListCarsQuery request, CancellationToken cancellationToken)
        {
            return await _dbContext.Car.ToListAsync(cancellationToken);
        }
    }
}