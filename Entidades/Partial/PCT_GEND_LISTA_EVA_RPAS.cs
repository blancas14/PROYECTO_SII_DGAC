using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_LISTA_EVA_RPAS
    {
        public T_GEND_LISTA_EVA_RPAS() { }
        [DataMember]
        public string XID_INFORME_LISTA_EVA_RPAS { get; set; }
        [DataMember]
        public string XID_ITEM_LISTA_EVA_RPAS { get; set; }
        [DataMember]
        public string ITEM { get; set; }
        [DataMember]
        public string NORMA { get; set; }
        [DataMember]
        public string DETALLE { get; set; }
        [DataMember]
        public bool FLG_CALIFICACION { get; set; }
        [DataMember]
        public bool FLG_RESPONDIO { get; set; }
    }
}
