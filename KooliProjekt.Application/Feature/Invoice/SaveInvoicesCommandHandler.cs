using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Invoice
{
    public class SaveInvoiceCommandHandler : IRequestHandler<SaveInvoiceCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public SaveInvoiceCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(SaveInvoiceCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            Data.Invoice? invoice;

            if (request.Id == 0)
            {
                invoice = new Data.Invoice();
                await _dbContext.Invoice.AddAsync(invoice, cancellationToken);
            }
            else
            {
                invoice = await _dbContext.Invoice
                    .FirstOrDefaultAsync(i => i.Id == request.Id, cancellationToken);

                if (invoice == null)
                {
                    result.AddError($"Invoice with Id {request.Id} was not found.");
                    return result;
                }
            }

            invoice.CarBrand = request.CarBrand;
            invoice.CarType = request.CarType;
            invoice.CarLicencePlate = request.CarLicencePlate;
            invoice.ClientName = request.ClientName;
            invoice.RentingId = request.RentingId;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}