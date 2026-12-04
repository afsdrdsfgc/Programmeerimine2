using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Car
{
    public class SaveCarCommandHandler : IRequestHandler<SaveCarCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public SaveCarCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<OperationResult> Handle(SaveCarCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            Data.Car? car;

            if (request.Id == 0)
            {
                car = new Data.Car();
                await _dbContext.Car.AddAsync(car, cancellationToken);
            }
            else
            {
                car = await _dbContext.Car
                    .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

                if (car == null)
                {
                    result.AddError($"Car with Id {request.Id} was not found.");
                    return result;
                }
            }

            car.Brand = request.Brand;
            car.Type = request.Type;
            car.Reserved = request.Reserved;
            car.LicencePlate = request.LicencePlate;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}