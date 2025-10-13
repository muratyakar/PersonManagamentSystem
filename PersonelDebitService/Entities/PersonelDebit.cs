namespace PersonelDebitService.Entities
{
    public class PersonelDebit
    {
        public int Id { get; set; }
        public int Code { get; set; }
        public int PersonelId { get; set; }
        public int BranchId { get; set; }
        public int FirmId { get; set; }
        public string Description { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public int Locked { get; set; }
        public int Deleted { get; set; }
        public int UpdatedBy { get; set; }
        public int CreatedBy { get; set; }
        public bool Amount { get; set; }
        public int DebitPersonelId { get; set; }
        public int CompanyId { get; set; }
        public string ApprovalNote { get; set; }
        public string ApprovalProcess { get; set; }
        public int Approved { get; set; }
    }
}
