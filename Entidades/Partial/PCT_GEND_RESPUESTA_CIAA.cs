using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public partial class T_GEND_RESPUESTA_CIAA
    {
        public T_GEND_RESPUESTA_CIAA() { }

        [DataMember]
        public string XID_RESPUESTA_CIAA { get; set; }

        [DataMember]
        public string XID_OBSERVACION_CIAA { get; set; }

        [DataMember]
        public HttpPostedFileBase[] file_solicitud { get; set; }

    }
}
