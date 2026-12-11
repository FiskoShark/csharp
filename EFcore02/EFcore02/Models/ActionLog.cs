using System;
using System.Collections.Generic;
using System.Text;

namespace EFcore02.Models
{
    public class ActionLog
    {
        public int Id { get; set; }
        public string ActionType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
