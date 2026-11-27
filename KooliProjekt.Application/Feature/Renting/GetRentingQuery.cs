using KooliProjekt.Application.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Renting
{
    public class GetRentingQuery : IRequest<Data.Renting?>
    {
        public int Id { get; set; }
    }

    public class GetRentingQueryHandler : IRequestHandler<GetRentingQuery, Data.Renting?>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetRentingQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Data.Renting?> Handle(GetRentingQuery request, CancellationToken cancellationToken)
        {
            return await _dbContext.Renting
                .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken);
        }
    }
}