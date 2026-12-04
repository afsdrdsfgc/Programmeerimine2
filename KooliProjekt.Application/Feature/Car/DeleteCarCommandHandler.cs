using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Car
{
    public class DeleteCarCommandHandler : IRequestHandler<DeleteCarCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public DeleteCarCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(DeleteCarCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var car = await _dbContext.Car
                .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

            if (car == null)
            {
                result.AddError($"Car with Id {request.Id} was not found.");
                return result;
            }

            _dbContext.Car.Remove(car);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}