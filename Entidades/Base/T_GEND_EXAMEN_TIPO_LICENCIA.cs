using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_EXAMEN_TIPO_LICENCIA
    {
        [DataMember]
        public int ID_EXAMEN_TIPO_LICENCIA { get; set; }

        [DataMember]
        public int ID_EXAMEN_COMLING_PVE { get; set; }

        [DataMember]
        public int ID_TIPO_LICENCIA { get; set; }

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
