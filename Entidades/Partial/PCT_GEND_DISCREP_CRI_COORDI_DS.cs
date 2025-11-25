using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_DISCREP_CRI_COORDI_DS
    {
        public T_GEND_DISCREP_CRI_COORDI_DS() { }

        [DataMember]
        public string XID_DISCREP_CRI_COORDI_DS { get; set; }

        [DataMember]
        public string XID_DISCREP_CRITICIDAD_DS { get; set; }

        [DataMember]
        public string XID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public string DES_COORDINACION { get; set; }

        [DataMember]
        public string DES_CRITICIDAD { get; set; }

    }
}
