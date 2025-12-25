using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Helper_Master.Models
{
    public class MenuItem
    {
        public int ObjId { get; set; }
        public string? ObjName { get; set; }
        public int ObjParentId { get; set; }
        public int ObjSeq { get; set; }
        public string? DeletedYn { get; set; }
        public int PanelId { get; set; }
        public string? Path { get; set; }
        public string? Title { get; set; }
        public string? Type { get; set; }
        public string? IconType { get; set; }
        public int IsCollapsed { get; set; }

        // Navigation property for hierarchy
        public List<MenuItem> Children { get; set; } = new List<MenuItem>();
    }
}
