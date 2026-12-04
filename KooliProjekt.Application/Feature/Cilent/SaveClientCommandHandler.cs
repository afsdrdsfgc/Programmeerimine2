using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Client
{
    public class SaveClientCommandHandler : IRequestHandler<SaveClientCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public SaveClientCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(SaveClientCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            Data.Client? client;

            if (request.Id == 0)
            {
                client = new Data.Client();
                await _dbContext.Client.AddAsync(client, cancellationToken);
            }
            else
            {
                client = await _dbContext.Client
                    .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

                if (client == null)
                {
                    result.AddError($"Client with Id {request.Id} was not found.");
                    return result;
                }
            }

            client.Name = request.Name;
            client.Email = request.Email;
            client.Password = request.Password;
            client.IsCurentlyRenting = request.IsCurentlyRenting;
            client.LogedIn = request.LogedIn;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}