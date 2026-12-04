using MediatR;

namespace KooliProjekt.Application.Features.Renting
{
    public class GetRentingQuery : IRequest<Data.Renting?>
    {
        public int Id { get; set; }
    }
}