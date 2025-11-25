using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GEND_DIM_INTER_RATING
    {
        public T_GEND_DIM_INTER_RATING()
        {
            XIDS_CRITERIO_EVALUACION_PVE = new List<string>();
            List_Criterio_Inter_Rating = new List<T_GEND_CRITERIO_INTER_RATING>();
        }

        [DataMember]
        public string XID_DIM_INTER_RATING { get; set; }

        [DataMember]
        public string XID_INTER_RATING_PVE { get; set; }

        [DataMember]
        public string XID_DIM_EVALUACION_PVE { get; set; }

        [DataMember]
        public string DESC_DIM_EVALUACION_PVE { get; set; }

        [DataMember]
        public List<string> XIDS_CRITERIO_EVALUACION_PVE { get; set; }

        [DataMember]
        public List<T_GEND_CRITERIO_INTER_RATING> List_Criterio_Inter_Rating { get; set; }
    }
}
