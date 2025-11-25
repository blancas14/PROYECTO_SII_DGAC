using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_DIM_RATING_FORM
    {
        public T_GEND_DIM_RATING_FORM()
        {
            XIDS_CRITERIO_EVALUACION_PVE = new List<string>();
            List_Criterio_Rating_Form = new List<T_GEND_CRITERIO_RATING_FORM>();
        }

        [DataMember]
        public string XID_DIM_RATING_FORM { get; set; }

        [DataMember]
        public string XID_SECCION_RATING_FORM { get; set; }

        [DataMember]
        public string XID_DIM_EVALUACION_PVE { get; set; }

        [DataMember]
        public string DESC_DIM_EVALUACION_PVE { get; set; }

        [DataMember]
        public List<string> XIDS_CRITERIO_EVALUACION_PVE { get; set; }

        [DataMember]
        public List<T_GEND_CRITERIO_RATING_FORM> List_Criterio_Rating_Form { get; set; }
    }
}
