namespace InventoryAssignmentService.Entities
{
    public class InventoryAssignment
    {
        public int Id { get; set; }
        public Guid? AssignmentCode { get; set; }
        public int? AssignmentId { get; set; }
        public int? InventoryId { get; set; }
        public DateTime? AssignmentDate { get; set; }
        public DateTime? AssignmentEndDate { get; set; }
        public bool? IsConsumable { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string? Description { get; set; }
        public string? SerialNumber { get; set; }
        public string? Brand { get; set; }
        public float? Price { get; set; }
        public float? Quantity { get; set; }
        public string? ImageUrl { get; set; }
        public bool? Locked { get; set; }
        public bool? Deleted { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
