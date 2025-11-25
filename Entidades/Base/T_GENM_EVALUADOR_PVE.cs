using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_EVALUADOR_PVE : BEPaginacion
    {
        [DataMember]
        public int ID_EVALUADOR_PVE { get; set; }

        [DataMember]
        public int ID_TRABAJADOR { get; set; }

        [DataMember]
        [Range(1, int.MaxValue, ErrorMessage = "The Rater Type field is required.")]
        public int ID_TIPO_EVALUADOR_PVE { get; set; }

        [DataMember]
        public int NRO_INTENTO { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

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
