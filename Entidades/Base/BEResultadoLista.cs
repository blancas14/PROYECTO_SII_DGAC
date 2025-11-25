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
    public class BEResultadoLista
    {
        [DataMember]        
        public int ID_DIMENSION_IDE { get; set; }

        [DataMember]
        public int ID_SUBDIMENSION_IDE { get; set; }
        
        [DataMember]        
        public int ID_RESULTADO_LISTA_DSA { get; set; }

    }
}
