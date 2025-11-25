using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public partial class T_GEND_ARCHIVO_LISTA_DSA
    {
        public T_GEND_ARCHIVO_LISTA_DSA()
        {
        }

        [DataMember]
        public string XID_ARCHIVO_LISTA_DSA { get; set; }

        [DataMember]
        public string XID_INSPECCION_LISTA_DSA { get; set; }

        [DataMember]
        public string XID_CONTENIDO_LISTA_DSA { get; set; }

        public HttpPostedFileBase[] file_solicitud { get; set; }                
    }
}
