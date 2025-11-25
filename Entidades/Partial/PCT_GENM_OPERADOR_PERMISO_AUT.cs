using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_OPERADOR_PERMISO_AUT
    {
        public T_GENM_OPERADOR_PERMISO_AUT() { }

        [DataMember]
        public string XID_PERMISO_VUELO { get; set; }
        public string XCONT_PERMISO { get; set; }
        public string XID_OPERADOR_PERMISO_AUT { get; set; }
        public string XID_HPERSONA_JURIDICA {get; set; }
        public string XID_PERSONA_JURIDICA { get; set; }
        public string DESC_PAIS_OPERADOR { get; set; }
    }
}
