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
    public partial class T_GEND_OPCION_CRITERIO_EVAL
    {
        [DataMember]
        [Encryption("ID_OPCION_CRITERIO_EVAL")]
        public string XID_OPCION_CRITERIO_EVAL { get; set; }

        [DataMember]
        [Encryption("ID_CRITERIO_EVALUACION_PVE")]
        public string XID_CRITERIO_EVALUACION_PVE { get; set; }

        [DataMember]
        public string XID_EST_SECCION_CRITERIO { get; set; }
    }
}
