using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_BANDEJA_IDE
    {
        public T_GENM_BANDEJA_IDE() { }

        [DataMember]
        public string XID_BANDEJA_IDE { get; set; }
        
        [DataMember]
        public string XID_PERSONA_NATURAL { get; set; }

        [DataMember]
        public string FULLNAME_PERSONA_NATURAL { get; set; }
                
        [DataMember]
        public string TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string FECHA_VENCIMIENTO { get; set; }

        [DataMember]
        public string ESTADO_USUARIO { get; set; }

        [DataMember]
        public int CODIGO { get; set; }

        [DataMember]
        public string LOGIN { get; set; }

        [DataMember]
        public string EMPRESA { get; set; }

        [DataMember]
        public string NRO_CORRELATIVO { get; set; }

        [DataMember]
        public string TIPO_IDE { get; set; }
    }
}
