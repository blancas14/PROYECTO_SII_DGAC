using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_EST_SECCION_CRITERIO
    {
        [DataMember]
        public string XID_EST_SECCION_CRITERIO { get; set; }

        [DataMember]
        public string XID_EST_SECCION_DIMENSION { get; set; }

        [DataMember]
        public string XID_CRITERIO_EVALUACION_PVE { get; set; }

        [DataMember]
        public string DESC_CRITERIO_EVALUACION { get; set; }

        [DataMember]
        public int ID_CONTROL_FORMULARIO_PVE { get; set; }

        [DataMember]
        public bool FLG_COMENTARIO { get; set; }

        [DataMember]
        public List<T_GEND_OPCION_CRITERIO_EVAL> List_Opcion_Criterio_Eval { get; set; }
    }
}
