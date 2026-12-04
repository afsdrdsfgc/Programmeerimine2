using MediatR;

namespace KooliProjekt.Application.Features.Invoice
{
    public class GetInvoiceQuery : IRequest<Data.Invoice?>
    {
        public int Id { get; set; }
    }
}