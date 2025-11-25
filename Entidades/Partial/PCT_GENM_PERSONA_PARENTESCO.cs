using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PERSONA_PARENTESCO
    {
        public T_GENM_PERSONA_PARENTESCO() { }

        [DataMember]
        public string XID_PERSONA_PARENTESCO { get; set; }
        [DataMember]
        public string XID_TRABAJADOR { get; set; }
        [DataMember]
        public string XID_TIPO_PARENTESCO { get; set; }
        [DataMember]
        public string XID_CONOCIDO_PARENTESCO { get; set; }
        [DataMember]
        public string XPERSONANATURAL { get; set; }
        [DataMember]
        public T_GENM_PERSONA_NATURAL o_GENM_PERSONA_NATURAL { get; set; }
        [DataMember]
        public string APE_PATERNO { get; set; }
        [DataMember]
        public string APE_MATERNO { get; set; }
        [DataMember]
        public string NOMBRE { get; set; }
        [DataMember]
        public string DESC_PARENTESCO { get; set; }
        [DataMember]
        public string DESC_GENERO { get; set; }
        [DataMember]
        public string STR_FEC_NACIMIENTO { get; set; }

        [DataMember]
        public bool FLG_RESPONSABLE { get; set; }

    }
}
