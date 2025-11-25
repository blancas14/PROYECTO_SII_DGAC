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
    public partial class T_GEND_AERONAVE_PA_BANDEJA
    {
        [DataMember]
        public int ID_AERONAVE_PA_BANDEJA { get; set; }

        [DataMember]
        public int ID_AERONAVE_PA { get; set; }

        [DataMember]
        public int ID_BANDEJA { get; set; }

        [DataMember]
        public int ID_SITUACION_BANDEJA { get; set; }

        [DataMember]
        public int ID_USUARIO_ENVIO { get; set; }

        [DataMember]
        public int ID_USUARIO_ORIGEN { get; set; }

        [DataMember]
        public int PASOS { get; set; }

        public string FLG_RECEPCIONADO { get; set; }

        public DateTime FEC_RECEPCIONADO { get; set; }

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
