namespace PaymentTypeService.Entities
{
    public class ExtraPaymentType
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
        public bool IsLocked { get; set; }
        public bool IsDeleted { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
