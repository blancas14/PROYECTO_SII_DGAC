using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GENM_PERSONA_PARENTESCO : BEPaginacion
    {
        [DataMember]
        public int ID_PERSONA_PARENTESCO { get; set; }
        [DataMember]
        public int ID_TIPO_PARENTESCO { get; set; }
        [DataMember]
        public int ID_CONOCIDO_PARENTESCO { get; set; }
        [DataMember]
        public int ID_PERSONA_NATURAL { get; set; }
        [DataMember]
        public bool FLG_ESTADO { get; set; }
        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }
    }
}
