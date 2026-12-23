using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Models
{
    public class Child : BaseModel
    {
        public string StudentId { get; set; }
        public string FullName { get; set; }
        public DateOnly? BirthDate {  get; set; }
        public string? Grade {  get; set; }
        public string? ImageUrl { get; set; }
        public int Age { get; set; }
        public int SchoolId { get; set; }
        public virtual School School { get; set; }
        public virtual Device Device { get; set; }
        public int ChildStatusId { get; set; }
        public ChildStatus ChildStatus { get; set; }
        public virtual ICollection<ParentChild> Parents { get; set; } = new HashSet<ParentChild>();
        public virtual ICollection<SafeZone> SafeZones { get; set; } = new HashSet<SafeZone>();
        public virtual ICollection<Notification> Notifications { get; set; } = new HashSet<Notification>();
        public virtual ICollection<Report> Reports { get; set; } = new HashSet<Report>();
    }
}
