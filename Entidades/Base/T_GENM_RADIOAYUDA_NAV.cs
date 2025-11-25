using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GENM_RADIOAYUDA_NAV : BEPaginacion
    {
        [DataMember]
        public int ID_RADIOAYUDA_NAV { get; set; }
        [DataMember]
        public int ID_AERODROMO { get; set; }
        [DataMember]
        public string VAR { get; set; }
        [DataMember]
        public string ID { get; set; }
        [DataMember]
        public string FRECUENCIA { get; set; }
        [DataMember]
        public string HORAS_FUNC { get; set; }
        [DataMember]
        public string COORDENADAS { get; set; }
        [DataMember]
        public string ELEVACION { get; set; }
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
