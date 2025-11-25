using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GENM_ACCESO_WWSS_SERVICE : BEPaginacion
    {
        [DataMember]
        public int ID_ACCESO_WWSS_SERVICE { get; set; }

        [DataMember]
        public int ID_USUARIO { get; set; }

        [DataMember]
        public bool FLG_ACTIVO { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public DateTime FEC_ACCESO { get; set; }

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
