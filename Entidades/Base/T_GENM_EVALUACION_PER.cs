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
    public partial class T_GENM_EVALUACION_PER
    {
        [DataMember]
        public int ID_EVALUACION_PER { get; set; }

        [DataMember]
        public int ID_PERSONA_SUPERVISADA { get; set; }

        [DataMember]
        public int ID_SUPERVISOR { get; set; }

        [DataMember]
        public int ID_DIRECCION_MTC_RRHH { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA_RRHH { get; set; }

        [DataMember]
        public string RESUMEN { get; set; }

        [DataMember]
        public string ACCIONES { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public string FLG_FINALIZADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }

    }
}
