using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_RESULTADO_EVAL_PER
    {
        [DataMember]
        public string NIVEL_ALACANZADO { get; set; }

        [DataMember]
        public string RECOMENDACIONES { get; set; }

        [DataMember]
        public string XID_PERSONA_SUPERVISADA { get; set; }

        [DataMember]
        public string XID_ORGANIGRAMA_PER { get; set; }

        [DataMember]
        public List<T_MAE_FORMATO_PER> l_T_MAE_FORMATO_PER { get; set; }

        [DataMember]
        public List<T_MAE_CALIFICACION_PER> l_T_MAE_CALIFICACION_PER { get; set; }

        [DataMember]
        public T_GENM_EVALUACION_PER o_T_GENM_EVALUACION_PER { get; set; }

        [DataMember]
        public List<T_MAE_GRADO_VALOR_PER> l_T_MAE_GRADO_VALOR_PER { get; set; }

    }
}
