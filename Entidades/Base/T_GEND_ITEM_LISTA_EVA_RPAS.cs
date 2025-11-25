using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GEND_ITEM_LISTA_EVA_RPAS
    {
        [DataMember]
        public int ID_ITEM_LISTA_EVA_RPAS { get; set; }
        [DataMember]
        public int ID_FORMATO_LISTA { get; set; }
        [DataMember]
        public string ITEM { get; set; }
        [DataMember]
        public string NORMA { get; set; }
        [DataMember]
        public string DETALLE { get; set; }
        [DataMember]
        public int ORDEN { get; set; }
        [DataMember]
        public bool FLG_CALIFICACION { get; set; }
        [DataMember]
        public bool FLG_ESTADO { get; set; }
        [DataMember]
        public bool FLG_ACTIVO { get; set; }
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
