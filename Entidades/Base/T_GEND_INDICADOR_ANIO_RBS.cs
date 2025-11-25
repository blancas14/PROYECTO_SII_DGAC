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
    public partial class T_GEND_INDICADOR_ANIO_RBS
    {
        [DataMember]
        public int ID_INDICADOR_ANIO_RBS { get; set; }

        [DataMember]
        public int ID_VIGILANCIA_RBS { get; set; }

        [DataMember]
        public int ID_INDICADOR_RBS { get; set; }

        [DataMember]
        public int ID_MES { get; set; }

        [DataMember]
        public int CANT_REALIZADOS { get; set; }

        [DataMember]
        public int CANT_RECHAZADOS { get; set; }

        [DataMember]
        public string INCIDENTE_RATE { get; set; }        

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
