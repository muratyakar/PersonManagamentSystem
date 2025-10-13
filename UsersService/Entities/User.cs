using Microsoft.AspNetCore.Components.Web;

namespace UserService.Entities
{
    public class User
    {
        public int Id { get; set; }
        public int? PersonelId { get; set; }
        public string Username { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Password { get; set; }
        public string? ProfilImage { get; set; }
        public int Role { get; set; }
        public bool IsLocked { get; set; }
        public bool IsDeleted { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? BirthDate { get; set; }

    }
}
