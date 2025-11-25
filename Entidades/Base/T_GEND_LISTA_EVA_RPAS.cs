using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GEND_LISTA_EVA_RPAS
    {
        [DataMember]
        public int ID_INFORME_LISTA_EVA_RPAS { get; set; }
        [DataMember]
        public int ID_ITEM_LISTA_EVA_RPAS { get; set; }
        [DataMember]
        public bool FLG_SI { get; set; }
        [DataMember]
        public bool FLG_NO { get; set; }
        [DataMember]
        public bool FLG_NA { get; set; }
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
