using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GEND_CRITERIO_INTER_RATING
    {
        [DataMember]
        public string XID_CRITERIO_INTER_RATING { get; set; }

        [DataMember]
        public string XID_DIM_INTER_RATING { get; set; }

        [DataMember]
        public string XID_CRITERIO_EVALUACION_PVE { get; set; }

        [DataMember]
        public int ID_CONTROL_FORMULARIO_PVE { get; set; }

        [DataMember]
        public string NOMBRE_CRITERIO { get; set; }

        [DataMember]
        public string DESC_CRITERIO_EVALUACION_PVE { get; set; }

        [DataMember]
        public bool FLG_COMENTARIO { get; set; }

        [DataMember]
        public List<T_GEND_OPCION_CRITERIO_EVAL> List_Opcion_Criterio_Eval { get; set; }
    }
}
