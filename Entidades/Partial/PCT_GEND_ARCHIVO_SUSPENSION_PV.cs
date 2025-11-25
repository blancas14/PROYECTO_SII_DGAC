using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ARCHIVO_SUSPENSION_PV
    {
        public T_GEND_ARCHIVO_SUSPENSION_PV() { }

        [DataMember]
        public string XID_ARCHIVO_SUSPENSION_PV { get; set; }

        [DataMember]
        public string XID_SUSPENSION_PV_DS { get; set; }

        [DataMember]
        public byte[] REPORTE_PDF { get; set; }

    }
}
