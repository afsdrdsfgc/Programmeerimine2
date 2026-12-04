using KooliProjekt.Application.Models;
using MediatR;

namespace KooliProjekt.Application.Features.Renting
{
    public class ListRentingQuery : IRequest<PagedResult<Data.Renting>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}