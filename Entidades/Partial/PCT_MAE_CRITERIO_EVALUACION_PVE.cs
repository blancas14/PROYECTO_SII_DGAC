using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public partial class T_MAE_CRITERIO_EVALUACION_PVE
    {
        public T_MAE_CRITERIO_EVALUACION_PVE()
        {
            List_Opcion_Criterio_Eval = new List<T_GEND_OPCION_CRITERIO_EVAL>();
        }

        [DataMember]
        [Encryption("ID_CRITERIO_EVALUACION_PVE")]
        public string XID_CRITERIO_EVALUACION_PVE { get; set; }

        [DataMember]
        public string XID_DIM_EVALUACION_PVE { get; set; }

        [DataMember]
        public string DESC_DIM_EVALUACION { get; set; }

        [DataMember]
        public string DESC_CONTROL_FORMULARIO { get; set; }

        [DataMember]
        public List<T_GEND_OPCION_CRITERIO_EVAL> List_Opcion_Criterio_Eval { get; set; }

        #region T_GEND_OPCION_CRITERIO_EVAL
        [DataMember]
        public string OPCION_CRITERIO { get; set; }

        [DataMember]
        public string XID_OPCION_CRITERIO_EVAL { get; set; }
        #endregion
    }
}
