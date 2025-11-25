using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GEND_LUZ_APROX_AERODROMO
    {
        [DataMember]
        public int ID_LUZ_APROX_AERODROMO { get; set; }
        [DataMember]
        public int ID_AERODROMO { get; set; }
        [DataMember]
        public string DESC_RWY { get; set; }
        [DataMember]
        public string DESC_TIPO { get; set; }
        [DataMember]
        public string DESC_COLOR { get; set; }
        [DataMember]
        public string DESC_PAPI { get; set; }
        [DataMember]
        public string DESC_LEN_LGT_TDZ { get; set; }
        [DataMember]
        public string LONG_E_E { get; set; }
        [DataMember]
        public string LONG_ORDE { get; set; }
        [DataMember]
        public string DESC_COLOR_WBAR { get; set; }
        [DataMember]
        public string DESC_LEN_SWY { get; set; }
        [DataMember]
        public string OBSERVACION { get; set; }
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
