namespace InventoryService.Models.Requests
{
    public class InventoryCreateRequest
    {
        public int CompanyId { get; set; }
        public string InventoryName { get; set; }
        public int UnitId { get; set; }
        public string? Description { get; set; }
        public float Price { get; set; }
        public bool IsConsumable { get; set; }
        public string? ImagePath { get; set; }
        public int CreatedBy { get; set; }
    }
}
