using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_PROGRAMA_ESPECIALIDAD
    {
        public T_GEND_PROGRAMA_ESPECIALIDAD() { }

        [DataMember]
        public string XID_DPROGRAMA_ESPECIALIDAD { get; set; }

        [DataMember]
        public string XID_MPROGRAMA_ESPECIALIDAD { get; set; }

        [DataMember]
        public string XID_DIRECCION_COORDINACION { get; set; }

        [DataMember]
        public bool FLG_REQUISITO { get; set; }

        [DataMember]
        public int ID_CAPACITACION_PERSONAL { get; set; }

        [DataMember]
        public string XID_CAPACITACION_PERSONAL { get; set; }

        [DataMember]
        public string STR_FEC_CAPACITACION { get; set; }

        [DataMember]
        public string STR_FEC_VIGENCIA_CAPACITACION { get; set; }

        [DataMember]
        public string STR_FEC_ALERTA { get; set; }

        [DataMember]
        public string SEMAFORO { get; set; }
    }
}
