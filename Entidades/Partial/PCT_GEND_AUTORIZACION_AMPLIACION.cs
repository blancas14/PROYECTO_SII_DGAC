using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_AUTORIZACION_AMPLIACION
    {
        public T_GEND_AUTORIZACION_AMPLIACION() { }

        [DataMember]
        public string XAUTORIZACION_AMPLIACION { get; set; }
        [DataMember]
        public string XAUTORIZACION { get; set; }
        [DataMember]
        public string XFECHA_INICIO { get; set; }
        [DataMember]
        public string XFECHA_FIN { get; set; }
        [DataMember]
        public string XFECHA_RESOLUCION { get; set; }
        [DataMember]
        public string XFECHA_PUBLICACION_PERUANO { get; set; }
    }
}
