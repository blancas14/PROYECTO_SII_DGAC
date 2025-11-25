using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_MONITOREO_NOTAM
    {
        public T_GENM_MONITOREO_NOTAM() { }

        [DataMember]
        public string XID_MONITOREO_NOTAM { get; set; }

        [DataMember]
        public string FECHA_REGISTRO { get; set; }

        [DataMember]
        public string FECHA_HORA_INICIO { get; set; }

        [DataMember]
        public string FECHA_HORA_FIN { get; set; }

        [DataMember]
        public string LOGIN { get; set; }

        [DataMember]
        public string ARCHIVO { get; set; }
    }
}
