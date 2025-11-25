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
    public partial class T_GENM_USUARIO_PVE
    {
        [DataMember]
        public int ID_USUARIO_PVE { get; set; }

        [DataMember]
        public string LOGIN { get; set; }

        [DataMember]
        public string PASSWORD { get; set; }

        [DataMember]
        public DateTime FEC_ULTIMO_LOGIN { get; set; }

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
