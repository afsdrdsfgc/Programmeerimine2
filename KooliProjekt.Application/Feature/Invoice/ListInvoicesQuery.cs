using KooliProjekt.Application.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Invoice
{
    public class ListInvoicesQuery : IRequest<List<Data.Invoice>>
    {
    }

    public class ListInvoicesQueryHandler : IRequestHandler<ListInvoicesQuery, List<Data.Invoice>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListInvoicesQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Data.Invoice>> Handle(ListInvoicesQuery request, CancellationToken cancellationToken)
        {
            return await _dbContext.Invoice.ToListAsync(cancellationToken);
        }
    }
}