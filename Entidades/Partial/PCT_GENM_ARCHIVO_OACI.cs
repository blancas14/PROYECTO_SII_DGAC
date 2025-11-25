using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_ARCHIVO_OACI
    {
        public T_GENM_ARCHIVO_OACI() { }

        [DataMember]
        public string XID_ARCHIVO_OACI { get; set; }

        [DataMember]
        public string XID_INFORME_OACI { get; set; }

        [DataMember]
        public string FECHA_REGISTRO { get; set; }
    }
}
