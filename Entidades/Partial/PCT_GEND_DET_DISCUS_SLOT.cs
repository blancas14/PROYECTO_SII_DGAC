using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_DET_DISCUS_SLOT
    {
        public T_GEND_DET_DISCUS_SLOT() { }

        [DataMember]
        public string XID_DET_DISCUS_SLOT { get; set; }

        [DataMember]
        public string ARCHIVO { get; set; }

        [DataMember]
        public string FECHA_HORA_PLAZO { get; set; }

        [DataMember]
        public string DESC_SITUACION { get; set; }

        [DataMember]
        public string DESC_FECHA_INICIO_PLAZO { get; set; }

        [DataMember]
        public string DESC_FECHA_FIN_PLAZO { get; set; }
    }
}
