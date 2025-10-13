namespace InventoryAssignmentService.DTOs
{
    public class InventoryAssignmentCreateDto
    {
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
    }
}
