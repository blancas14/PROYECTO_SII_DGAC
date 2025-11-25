using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PROGRAMA_ESPECIALIDAD
    {
        public T_GENM_PROGRAMA_ESPECIALIDAD() { }

        [DataMember]
        public string XID_MPROGRAMA_ESPECIALIDAD { get; set; }

        [DataMember]
        public string XID_DIRECCION_COORDINACION { get; set; }

        [DataMember]
        public T_GEND_DIRECCION_COORDINACION o_GEND_DIRECCION_COORDINACION { get; set; }

        [DataMember]
        public bool FLG_UPDATE { get; set; }
    }
}
