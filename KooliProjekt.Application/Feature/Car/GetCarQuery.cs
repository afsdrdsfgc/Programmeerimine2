using KooliProjekt.Application.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Car
{
    public class GetCarQuery : IRequest<Data.Car?>
    {
        public int Id { get; set; }
    }

    public class GetCarQueryHandler : IRequestHandler<GetCarQuery, Data.Car?>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetCarQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Data.Car?> Handle(GetCarQuery request, CancellationToken cancellationToken)
        {
            return await _dbContext.Car
                .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);
        }
    }
}