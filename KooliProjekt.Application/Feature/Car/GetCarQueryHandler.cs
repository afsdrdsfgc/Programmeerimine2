using KooliProjekt.Application.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Car
{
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
				.AsNoTracking()
				.FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);
		}
	}
}