namespace PaymentTypeService.Models.Responses
{
    public class ExtraPaymentTypeResponse
    {
        public int Id { get; set; }
        public int? Order { get; set; }
        public int? CompanyId { get; set; }
        public int? Type { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? PaymentFeeJson { get; set; }
        public string? PaymentMethodJson { get; set; }
        public string? PaymentPeriodJson { get; set; }
        public bool? HasEndDate { get; set; }
        public bool? HasFile { get; set; }
        public bool? HasChild { get; set; }
        public bool? HasMaternity { get; set; }
        public bool? HasInsurance { get; set; }
        public bool? HasInternationalTravel { get; set; }
        public bool? HasDomesticTravel { get; set; }
        public bool? HasPayroll { get; init; }
        public bool? HasMail { get; set; }
        public bool? HasInstallment { get; set; }
        public bool? HasRate { get; set; }
    }
}
