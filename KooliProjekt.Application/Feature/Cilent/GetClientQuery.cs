using KooliProjekt.Application.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Client
{
    public class GetClientQuery : IRequest<Data.Client?>
    {
        public int Id { get; set; }
    }

    public class GetClientQueryHandler : IRequestHandler<GetClientQuery, Data.Client?>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetClientQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Data.Client?> Handle(GetClientQuery request, CancellationToken cancellationToken)
        {
            return await _dbContext.Client
                .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);
        }
    }
}