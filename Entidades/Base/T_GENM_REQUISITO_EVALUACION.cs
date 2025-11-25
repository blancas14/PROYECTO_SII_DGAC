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
    public partial class T_GENM_REQUISITO_EVALUACION
    {
        [DataMember]
        public int ID_REQUISITO_EVALUACION { get; set; }

        [DataMember]
        public int ID_EVAL_PRACTICA_ONLINE { get; set; }

        [DataMember]
        public DateTime FEC_VENCIMIENTO { get; set; }

        [DataMember]
        public int ID_RES_EVAL_EXAMEN { get; set; }

        [DataMember]
        public string HORAS_TOTAL { get; set; }

        [DataMember]
        public string HORAS_DOBLE { get; set; }

        [DataMember]
        public string HORAS_DIURNO { get; set; }

        [DataMember]
        public string HORAS_NOCTURNO { get; set; }

        [DataMember]
        public string HORAS_IFR { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public bool FLG_EXAMEN { get; set; }

        [DataMember]
        public bool FLG_APTO { get; set; }

        [DataMember]
        public bool FLG_HORAS { get; set; }

    }
}
