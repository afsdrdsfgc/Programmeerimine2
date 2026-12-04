using KooliProjekt.Application.Models;
using MediatR;

namespace KooliProjekt.Application.Features.Client
{
    public class ListClientQuery : IRequest<PagedResult<Data.Client>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}