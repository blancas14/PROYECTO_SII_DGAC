using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_FABRICANTE_PA
    {
        public T_GENM_FABRICANTE_PA()
        {
        }
        
        [DataMember]
        public string XFABRICANTEPA { get; set; }
    }
}
