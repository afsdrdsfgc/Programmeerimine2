using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Renting
{
    public class DeleteRentingCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
    }
}