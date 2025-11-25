using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_EXPLOTADOR_SERVICIO
    {
        [DataMember]
        public string XID_EXPLOTADOR_SERVICIO { get; set; }
        [DataMember]
        public string XID_AERODROMO { get; set; }
        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        public string OACI { get; set; }
        [DataMember]
        public string XFECHA_INICIO { get; set; }
        [DataMember]
        public string XFECHA_FIN { get; set; }
        
    }
}
