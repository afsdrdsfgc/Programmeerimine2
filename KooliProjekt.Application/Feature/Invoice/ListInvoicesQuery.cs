using KooliProjekt.Application.Models;
using MediatR;

namespace KooliProjekt.Application.Features.Invoice
{
    public class ListInvoiceQuery : IRequest<PagedResult<Data.Invoice>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}