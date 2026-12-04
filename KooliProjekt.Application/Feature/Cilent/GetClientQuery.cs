using MediatR;

namespace KooliProjekt.Application.Features.Client
{
    public class GetClientQuery : IRequest<Data.Client?>
    {
        public int Id { get; set; }
    }
}