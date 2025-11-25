using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GENM_INTER_RATING_PVE
    {
        public T_GENM_INTER_RATING_PVE()
        {
            XIDS_DIM_EVALUACION_PVE = new List<string>();
        }

        [DataMember]
        public string XID_INTER_RATING_PVE { get; set; }

        [DataMember]
        public string XID_ESTRUCTURA_EXAMEN_PVE { get; set; }

        [DataMember]
        public List<string> XIDS_DIM_EVALUACION_PVE { get; set; }
    }
}
