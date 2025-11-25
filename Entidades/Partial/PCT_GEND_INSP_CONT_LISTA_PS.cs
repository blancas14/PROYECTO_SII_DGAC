using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_INSP_CONT_LISTA_PS
    {
        public T_GEND_INSP_CONT_LISTA_PS() { }

        [DataMember]
        public string XID_INSP_CONT_LISTA_PS { get; set; }

        [DataMember]
        public string XID_INSPECCION_PS { get; set; }

        [DataMember]
        public string XID_CONTENIDO_LISTA_PS { get; set; }

        [DataMember]
        public string RESULTADO_LISTA_PS { get; set; }
    }
}
