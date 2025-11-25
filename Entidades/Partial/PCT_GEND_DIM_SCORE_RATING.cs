using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_DIM_SCORE_RATING
    {
        [DataMember]
        public string XID_DIM_SCORE_RATING { get; set; }

        [DataMember]
        public string XID_SECCION_RATING_FORM { get; set; }

        [DataMember]
        public string XID_DIM_EVALUACION_PVE { get; set; }

        [DataMember]
        public string DESC_DIM_EVALUACION_PVE { get; set; }
    }
}
