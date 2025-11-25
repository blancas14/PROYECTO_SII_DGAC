using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ARCHIVO_PAC_DS
    {
        public T_GEND_ARCHIVO_PAC_DS() { }

        [DataMember]
        public string XID_ARCHIVO_PAC_DS { get; set; }

        [DataMember]
        public string XID_DISCREPANCIA_PAC_DS { get; set; }

        [DataMember]
        public int ID_DISCREPANCIA { get; set; }
    }
}
