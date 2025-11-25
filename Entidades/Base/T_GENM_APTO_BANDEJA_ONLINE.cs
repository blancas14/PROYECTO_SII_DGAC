using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_APTO_BANDEJA_ONLINE : BEPaginacion
    {
        [DataMember]
        public int ID_APTO_BANDEJA_ONLINE { get; set; }

        [DataMember]
        public int ID_PAGO_ONLINE { get; set; }

        [DataMember]
        public int ID_USUARIO_GENERA { get; set; }

        [DataMember]
        public DateTime FEC_GENERA { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public string ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }
    }
}
