using KooliProjekt.Application.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Invoice
{
    public class GetInvoiceQueryHandler : IRequestHandler<GetInvoiceQuery, Data.Invoice?>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetInvoiceQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Data.Invoice?> Handle(GetInvoiceQuery request, CancellationToken cancellationToken)
        {
            return await _dbContext.Invoice
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == request.Id, cancellationToken);
        }
    }
}