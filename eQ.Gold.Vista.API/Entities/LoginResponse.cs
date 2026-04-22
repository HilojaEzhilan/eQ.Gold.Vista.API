using System.Collections.Generic;

namespace eQ.Gold.Vista.API.Entities
{
    public class LoginResponse
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string? Email { get; set; }
        public long? Mobile { get; set; }
        public bool IsApprover { get; set; }
        public int? UserType { get; set; }
        public int? BranchId { get; set; }
        public List<string> Roles { get; set; } = new();
    }
}
