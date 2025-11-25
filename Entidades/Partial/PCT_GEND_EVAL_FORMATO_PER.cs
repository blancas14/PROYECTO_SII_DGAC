using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial  class T_GEND_EVAL_FORMATO_PER
    {
        public T_GEND_EVAL_FORMATO_PER() { }

        [DataMember]
        public string XID_EVAL_FORMATO_PER { get; set; }

        [DataMember]
        public string XID_PERSONA_SUPERVISADA { get; set; }

        [DataMember]
        public string XID_ORGANIGRAMA_PER { get; set; }

        [DataMember]
        public string XID_SUPERVISADO { get; set; }

        [DataMember]
        public List<T_MAE_FORMATO_PER> l_T_MAE_FORMATO_PER { get; set; }

        [DataMember]
        public List<T_MAE_CALIFICACION_PER> l_T_MAE_CALIFICACION_PER { get; set; }

        [DataMember]
        public T_GENM_EVALUACION_PER o_T_GENM_EVALUACION_PER { get; set; }
    }
}
