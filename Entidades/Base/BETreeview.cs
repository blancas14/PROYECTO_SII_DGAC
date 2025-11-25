using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class BETreeView
    {
        public string id { get; set; }
        public string parentId { get; set; }
        public bool expanded { get; set; }
        public string text { get; set; }
        public bool selected { get; set; }
        public bool hasChildren { get; set; }
        public List<BETreeView> items { get; set; }
        public string eschecked { get; set; }
        public bool @checked { get; set; }
        public string spriteCssClass { get; set; }
        public bool esItemEvaluacion { get; set; }
        public bool isDisabled { get; set; }
        public string title { get; set; }
        public int nivel { get; set; }
    }
}
