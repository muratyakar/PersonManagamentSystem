using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginsService.Core.Entities
{
    public class LoginRecord
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public int? UserId { get; set; }
        public string? FullName { get; set; }
        public string? Role { get; set; }
        public string? Username { get; set; }
        public string? Domain { get; set; }
        public DateTime? LoginTime { get; set; }
        public DateTime? LastActionTime { get; set; }
        public DateTime? LogoutTime { get; set; }
        public string? Data { get; set; }
        public string? Verification { get; set; }
    }
}
