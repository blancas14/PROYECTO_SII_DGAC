using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_INSPECCION_MEDICO
    {
        public T_MAE_TIPO_INSPECCION_MEDICO() { }

        [DataMember]
        public string XID_TIPO_INSPECCION_MEDICO { get; set; }

        [DataMember]
        public string XID_GIRO { get; set; }

        [DataMember]
        public int T_PROGRAMADO { get; set; }

        [DataMember]
        public int T_PLANIFICADO { get; set; }

        [DataMember]
        public int T_CUMPLIDO { get; set; }
    }
}
