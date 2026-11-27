using KooliProjekt.Application.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Renting
{
    public class ListRentingsQuery : IRequest<List<Data.Renting>>
    {
    }

    public class ListRentingsQueryHandler : IRequestHandler<ListRentingsQuery, List<Data.Renting>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListRentingsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Data.Renting>> Handle(ListRentingsQuery request, CancellationToken cancellationToken)
        {
            return await _dbContext.Renting.ToListAsync(cancellationToken);
        }
    }
}