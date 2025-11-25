using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_TP_AERO_PERSONA_JUR
    {
        [DataMember]
        public string XID_TP_AERO_PERSONA_JUR { get; set; }

        [DataMember]
        public string XID_TIPO_AERONAVE_MODELO { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string ABREVIACION { get; set; }
    }
}
