using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Client
{
    public class DeleteClientCommandHandler : IRequestHandler<DeleteClientCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public DeleteClientCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(DeleteClientCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var client = await _dbContext.Client
                .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

            if (client == null)
            {
                result.AddError($"Client with Id {request.Id} was not found.");
                return result;
            }

            _dbContext.Client.Remove(client);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}