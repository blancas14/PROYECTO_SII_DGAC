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
    public partial class T_GENM_CALIFICACION_SCORE_PT
    {
        [DataMember]
        public int ID_SCORE_PARCIAL_RATING {  get; set; }
       [DataMember]
        public string ID_CALIFICACION_RATING { get; set; }
        [DataMember]
        public string ID_DIM_EVALUACION_PVE { get; set; }
        [DataMember]
        public string DESC_DIM_EVALUACION_PVE { get; set; }
        [DataMember]
        public string ID_SCORE_COMLING_PVE { get; set; }

        [DataMember]
        public string DESC_SCORE_COMLING_PVE { get; set; }

    }
}
 