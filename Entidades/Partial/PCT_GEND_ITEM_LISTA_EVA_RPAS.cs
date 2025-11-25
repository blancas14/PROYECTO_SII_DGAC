using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ITEM_LISTA_EVA_RPAS
    {
        public T_GEND_ITEM_LISTA_EVA_RPAS() { }
        [DataMember]
        public string XID_FORMATO_LISTA { get; set; }
        [DataMember]
        public string XID_ITEM_LISTA_EVA_RPAS { get; set; }
        [DataMember]
        public string XID_ITEM_ORIGEN_LISTA_EVA { get; set; }
    }
}
