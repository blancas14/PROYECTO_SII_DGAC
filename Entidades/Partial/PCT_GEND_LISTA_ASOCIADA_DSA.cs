using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    
    public partial class T_GEND_LISTA_ASOCIADA_DSA
    {
        public T_GEND_LISTA_ASOCIADA_DSA() { }
        
        [DataMember]
        public string XID_LISTA_ASOCIADA_DSA { get; set; }

        [DataMember]
        public string XID_LISTA_VERIFICACION_DSA { get; set; }

        [DataMember]
        public int ID_LISTA_ANTERIOR { get; set; }

        [DataMember]
        public string DESCRIPCION_LISTA_ANTERIOR { get; set; }

    }
}
