using KooliProjekt.Application.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Client
{
    public class ListClientsQuery : IRequest<List<Data.Client>>
    {
    }

    public class ListClientsQueryHandler : IRequestHandler<ListClientsQuery, List<Data.Client>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListClientsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Data.Client>> Handle(ListClientsQuery request, CancellationToken cancellationToken)
        {
            return await _dbContext.Client.ToListAsync(cancellationToken);
        }
    }
}