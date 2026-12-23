using SmartKidsGuard.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Helper_Model
{
    public enum AIResponseType
    {
        Advice,
        Warning
    }
    public class AIResponseModel
    {
        [Required]
        public int ChildId { get; set; }
        [Required]
        public AIResponseType Type { get; set; }
        [Required]
        public string Message { get; set; }
    }
}
