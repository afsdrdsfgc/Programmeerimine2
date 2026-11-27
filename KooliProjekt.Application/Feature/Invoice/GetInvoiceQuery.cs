using KooliProjekt.Application.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Invoice
{
    public class GetInvoiceQuery : IRequest<Data.Invoice?>
    {
        public int Id { get; set; }
    }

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
                .FirstOrDefaultAsync(i => i.Id == request.Id, cancellationToken);
        }
    }
}