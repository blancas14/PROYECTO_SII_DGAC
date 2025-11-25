using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_RESULTADO_EXAMEN
    {
        [DataMember]
        public int ID_RESULTADO_EXAMEN { get; set; }

        [DataMember]
        public string EVAL_NRO_FICHA { get; set; }

        [DataMember]
        public int ID_LOCAL_MEDICO { get; set; }

        [DataMember]
        public string FLG_EVALUACION { get; set; }

        [DataMember]
        public string COD_EXAMEN { get; set; }

        [DataMember]
        public int ID_TIPO_RESULTADO_EXAMEN { get; set; }

        [DataMember]
        public string OBS_EXAMEN { get; set; }

        [DataMember]
        public int ID_TIPO_CONTROL_MEDICO { get; set; }

        [DataMember]
        public int NUM_EXAM { get; set; }

        [DataMember]
        public string FLG_ESTADO { get; set; }
              
        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public string COD_EXAMINADOR { get; set; }
    }
}
