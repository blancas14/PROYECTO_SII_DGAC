using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GENM_PISTA_DISTANCIA : BEPaginacion
    {
        [DataMember]
        public int ID_PISTA_DISTANCIA { get; set; }
        [DataMember]
        public int ID_AERODROMO { get; set; }
        [DataMember]
        public string RWY { get; set; }
        [DataMember]
        public string TORA { get; set; }
        [DataMember]
        public string TODA { get; set; }
        [DataMember]
        public string ASDA { get; set; }
        [DataMember]
        public string LDA { get; set; }
        [DataMember]
        public string OBSERVACIONES { get; set; }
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
