using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_TITULO_PROFESIONAL
    {
        public T_GENM_TITULO_PROFESIONAL() { }

        [DataMember]
        public string XID_TITULO_PROFESIONAL { get; set; }
    }
}
