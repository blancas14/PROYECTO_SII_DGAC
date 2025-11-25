using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_LICENCIA_EVA_MED
    {
        public T_GEND_LICENCIA_EVA_MED(){}

        [DataMember]
        public string XID_LICENCIA_EVA_MED { get; set; }

        [DataMember]
        public string XID_LICENCIA { get; set; }

        [DataMember]
        public string XID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        public string XID_RES_EVAL_EXAMEN { get; set; }

        [DataMember]
        public string XID_TRAMITE_EVALUACION { get; set; }

        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string XID_TIPO_MOTIVO_EVA_LIC { get; set; }

    }
}
