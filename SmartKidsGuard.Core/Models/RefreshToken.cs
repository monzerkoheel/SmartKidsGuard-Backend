using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Models
{
    public class RefreshToken : BaseModel
    {
        public string Token { get; set; }
        public DateTime ExpirationDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsRevoked { get; set; } = false;
        public bool IsExpired => DateTime.UtcNow >= ExpirationDate;
        public bool IsActive => !IsRevoked && !IsExpired;
        public string? ParentId { get; set; }
        public virtual Parent? Parent { get; set; }
    }
}
