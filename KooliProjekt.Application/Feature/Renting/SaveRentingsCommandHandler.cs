using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Renting
{
    public class SaveRentingCommandHandler : IRequestHandler<SaveRentingCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public SaveRentingCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(SaveRentingCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            Data.Renting? renting;

            if (request.Id == 0)
            {
                renting = new Data.Renting();
                await _dbContext.Renting.AddAsync(renting, cancellationToken);
            }
            else
            {
                renting = await _dbContext.Renting
                    .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken);

                if (renting == null)
                {
                    result.AddError($"Renting with Id {request.Id} was not found.");
                    return result;
                }
            }

            renting.StartDate = request.StartDate;
            renting.EndDate = request.EndDate;
            renting.TimePrice = (int)request.TimePrice;
            renting.KmBegining = request.KmBegining;
            renting.KmEnd = request.KmEnd;
            renting.DistancePrice = (int)request.DistancePrice;
            renting.CarLicencePlate = request.CarLicencePlate;
            renting.ClientId = request.ClientId;
            renting.CarId = request.CarId;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}