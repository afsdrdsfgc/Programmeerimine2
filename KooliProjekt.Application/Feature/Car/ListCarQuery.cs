using KooliProjekt.Application.Models;
using MediatR;

namespace KooliProjekt.Application.Features.Car
{
    public class ListCarQuery : IRequest<PagedResult<Data.Car>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}