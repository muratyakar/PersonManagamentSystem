namespace InventoryService.Models.Responses
{
    public class InventoryResponse
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string InventoryName { get; set; }
        public int UnitId { get; set; }
        public string? Description { get; set; }
        public float Price { get; set; }
        public bool IsConsumable { get; set; }
        public string? ImagePath { get; set; }
        public bool Locked { get; set; }
        public bool Deleted { get; set; }
        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
