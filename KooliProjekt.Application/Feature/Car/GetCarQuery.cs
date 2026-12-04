using MediatR;

namespace KooliProjekt.Application.Features.Car
{
    public class GetCarQuery : IRequest<Data.Car?>
    {
        public int Id { get; set; }
    }
}