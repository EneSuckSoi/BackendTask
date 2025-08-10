using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Domain.Entities
{
    public enum Role
    {
        Admin,
        Manager,
        Viewer
    }

    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid(); // Otomatik GUID
        public string Username { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string Email { get; set; } = null!;
        public Role Role { get; set; }
    }
}