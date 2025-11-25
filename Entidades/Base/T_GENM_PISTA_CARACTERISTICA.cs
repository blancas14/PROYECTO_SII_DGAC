using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GENM_PISTA_CARACTERISTICA : BEPaginacion
    {
        [DataMember]
        public int ID_PISTA_CARACTERISTICA { get; set; }
        [DataMember]
        public int ID_AERODROMO { get; set; }
        [DataMember]
        public string NR_RWY { get; set; }
        [DataMember]
        public string BRG_GEO_MAG { get; set; }
        [DataMember]
        public string DIMEN_RWY { get; set; }
        [DataMember]
        public string RESIS_PCN_SFC { get; set; }
        [DataMember]
        public string COORDENADAS { get; set; }
        [DataMember]
        public string ELEVACION { get; set; }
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
