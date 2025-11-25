using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_MONITOREO_EXAM_COMLING
    {
        [DataMember]
        public string XID_MONITOREO_EXAM_COMLING { get; set; }

        [DataMember]
        public string XID_EVALUACION_COMLING_PVE { get; set; }

        [DataMember]
        public string XID_EVENTO_EXAMEN_PVE { get; set; }

        [DataMember]
        public string DESC_EVENTO_EXAMEN { get; set; }

        [DataMember]
        public string XFECHA_EVENTO_EXAMEN { get; set; }

        [DataMember]
        public string LOGIN { get; set; }
    }
}
