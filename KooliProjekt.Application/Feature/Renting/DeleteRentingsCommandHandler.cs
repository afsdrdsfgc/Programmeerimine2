using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Renting
{
    public class DeleteRentingCommandHandler : IRequestHandler<DeleteRentingCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public DeleteRentingCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(DeleteRentingCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var renting = await _dbContext.Renting
                .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken);

            if (renting == null)
            {
                result.AddError($"Renting with Id {request.Id} was not found.");
                return result;
            }

            _dbContext.Renting.Remove(renting);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}