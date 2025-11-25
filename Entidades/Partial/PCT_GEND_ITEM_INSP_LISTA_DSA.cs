using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ITEM_INSP_LISTA_DSA
    {
        public T_GEND_ITEM_INSP_LISTA_DSA() { }

        [DataMember]
        public string XID_ITEM_INSP_LISTA_DSA { get; set; }

        [DataMember]
        public string XID_INSPECCION_LISTA_DSA { get; set; }

        [DataMember]
        public string XID_RESULTADO_LISTA_DSA { get; set; }

        [DataMember]
        public string XID_CONTENIDO_LISTA_DSA { get; set; }
    }
}
