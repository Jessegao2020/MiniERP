using System.ComponentModel.DataAnnotations;

namespace MiniERP.Models
{
    public class Quotations
    {
        [Key]
        public string? QuotationId { get; set; }
        public string? Created { get; set; }

        // Customer Info
        public string? CustomerName { get; set; }
        public string? CustomerAddressStreet { get; set; }
        public string? CustomerAddressCity { get; set; }
        public string? CustomerAddressPostalCode { get; set; }
        public string? CustomerAddressCountry { get; set; }
        public string? CustomerContactPerson { get; set; }
        public string? CustomerContactTitle { get; set; }

        // Quotation Editor Info
        public string? QuotationCreator { get; set; }
        public string? QuotationCreatorEmail { get; set; }
        public string? QuotationCreatorPhone { get; set; }
        public string? DeliveryTerm { get; set; }
        public string? DeliveryTime { get; set; }
        public string? PaymentTerm { get; set; }
        public string? Validity { get; set; }
        public string? Note { get; set; }

        // Quotation Items
        public virtual List<QuotationItems>? QuotationItems { get; set; }
    }
}
