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
    [Obsolete("Esta clase está obsoleto. Usa la clase T_GENM_RATING_FORM_PVE en su lugar.")]
    public partial class T_GEND_EST_SECCION_DIMENSION
    {
        [DataMember]
        public int ID_EST_SECCION_DIMENSION { get; set; }

        [DataMember]
        public int ID_ESTRUCTURA_SECCION_PVE { get; set; }

        [DataMember]
        public int ID_DIM_EVALUACION_PVE { get; set; }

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
