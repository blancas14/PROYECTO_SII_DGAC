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
    public partial class T_GEND_DIM_SCORE_RATING
    {
        [DataMember]
        public int ID_DIM_SCORE_RATING { get; set; }

        [DataMember]
        public int ID_SECCION_RATING_FORM { get; set; }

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
