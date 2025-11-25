using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_DET_CONTENEDOR_DSA
    {
        public T_GEND_DET_CONTENEDOR_DSA() { }

        [DataMember]
        public string XID_DET_CONTENEDOR_DSA { get; set; }

        [DataMember]
        public string XID_CONTENIDO_LISTA_DSA { get; set; }

        [DataMember]
        public string XID_CONTENEDOR_DSA { get; set; }              

        [DataMember]
        public List<T_MAE_CONTENEDOR_DSA> l_T_MAE_CONTENEDOR_DSA { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public int ID_DETALLE_CONTENEDOR_DSA { get; set; }

    }
}
