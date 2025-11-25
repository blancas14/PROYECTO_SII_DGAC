using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_OPERADOR_AERODROMO
    {
        public T_GENM_OPERADOR_AERODROMO() { }
        [DataMember]
        public string XID_OPERADOR_AERODROMO { get; set; }
        [DataMember]
        public string XID_AERODROMO { get; set; }
        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        public string XID_ESTADO_AUTO_CERT { get; set; }

        [DataMember]
        public string XID_TITULARIDAD { get; set; }

        [DataMember]
        public string XID_USO { get; set; }
    }
}
