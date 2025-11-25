using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GENM_CONSULTA_WWSS_SERVICE
    {
        [DataMember]
        public int ID_CONSULTA_WWSS_SERVICE { get; set; }

        [DataMember]
        public int ID_DACCESO_WWSS_SERVICE { get; set; }

        [DataMember]
        public string STR_DATO { get; set; }

        [DataMember]
        public DateTime FEC_CONSULTA { get; set; }

        [DataMember]
        public bool FLG_EXITO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_WWSS_SERVICE { get; set; }
    }
}
