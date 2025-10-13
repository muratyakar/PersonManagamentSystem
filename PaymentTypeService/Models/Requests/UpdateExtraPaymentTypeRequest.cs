namespace PaymentTypeService.Models.Requests
{
    public class UpdateExtraPaymentTypeRequest : CreateExtraPaymentTypeRequest
    {
        public int Id { get; set; }
    }
}
