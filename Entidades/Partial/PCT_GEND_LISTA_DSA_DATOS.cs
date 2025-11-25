using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_LISTA_DSA_DATOS
    {
        public T_GEND_LISTA_DSA_DATOS() { }

        [DataMember]
        public string XID_LISTA_DSA_DATOS { get; set; }

        [DataMember]
        public string XID_LISTA_VERIFICACION_DSA { get; set; }

        [DataMember]
        public string XID_DATOS_LISTA_DSA { get; set; }
    }
}
