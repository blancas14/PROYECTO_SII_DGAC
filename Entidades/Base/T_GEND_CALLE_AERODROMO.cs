using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GEND_CALLE_AERODROMO
    {
        [DataMember]
        public int ID_CALLE_AERODROMO { get; set; }
        [DataMember]
        public int ID_AERODROMO { get; set; }
        [DataMember]
        public string DESC_ANCHURA { get; set; }
        [DataMember]
        public string DESC_SUPERFICIE { get; set; }
        [DataMember]
        public string DESC_RESISTENCIA { get; set; }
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

        [DataMember]
        public string NR_TWY { get; set; }
    }
}
