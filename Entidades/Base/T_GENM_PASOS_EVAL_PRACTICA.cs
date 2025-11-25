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
    public partial class T_GENM_PASOS_EVAL_PRACTICA
    {
        [DataMember]
        public int ID_PASOS_EVAL_PRACTICA { get; set; }

        [DataMember]
        public int ID_EVAL_PRACTICA_ONLINE { get; set; }

        [DataMember]
        public int ID_SITUACION_EVAL_PRACTICA { get; set; }

        [DataMember]
        public int PASO { get; set; }

        [DataMember]
        public bool FLG_ACTIVO { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public bool FLG_SITUACION { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        public T_GENM_PROGRAMACION_EVALUACION o_GENM_PROGRAMACION_EVALUACION { get; set; }

        public T_GENM_INSPECCION_EVALUACION o_GENM_INSPECCION_EVALUACION { get; set; }

        [DataMember]
        public List<T_GENM_PASOS_EVAL_PRACTICA> l_T_Pasos_Evaluacion { get; set; }
    }
}
