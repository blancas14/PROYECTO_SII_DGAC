using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Helpers
{
    public class DataColumnAttribute : Attribute
    {
        public string Title { get; set; }
        public int Order { get; set; }

        public DataColumnAttribute(string title)
        {
            Title = title;
        }
    }
}
