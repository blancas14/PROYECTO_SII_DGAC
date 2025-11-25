using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ARCHIVO_REGISTRA_VUELO
    {
        public T_GEND_ARCHIVO_REGISTRA_VUELO()
        {
        }

        [DataMember]
        public string XID_ARCHIVO_REGISTRA_VUELO { get; set; }

        [DataMember]
        public string XID_REGISTRADOR_VUELO { get; set; }

        [DataMember]
        public byte[] REPORTE_PDF { get; set; }
    }
}
