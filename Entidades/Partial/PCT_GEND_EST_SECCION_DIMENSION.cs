using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_EST_SECCION_DIMENSION
    {
        public T_GEND_EST_SECCION_DIMENSION()
        {
            XIDS_CRITERIO_EVALUACION_PVE = new List<string>();
        }

        [DataMember]
        public string XID_EST_SECCION_DIMENSION { get; set; }

        [DataMember]
        public string XID_ESTRUCTURA_SECCION_PVE { get; set; }

        [DataMember]
        public string XID_DIM_EVALUACION_PVE { get; set; }

        [DataMember]
        public string XID_ESTRUCTURA_EXAMEN_PVE { get; set; }

        [DataMember]
        public string DESC_DIM_EVALUACION { get; set; }

        [DataMember]
        public string DESC_ESTRUCTURA_SECCION { get; set; }

        [DataMember]
        public List<string> XIDS_CRITERIO_EVALUACION_PVE { get; set; }

        [DataMember]
        public List<T_GEND_EST_SECCION_CRITERIO> List_Est_Seccion_Criterio { get; set; }
    }
}
