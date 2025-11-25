using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_HDERIVACION_PERMISO_AUT
    {
        public T_GEND_HDERIVACION_PERMISO_AUT()
        {

        }

        [DataMember]
        public string XID_HDERIVACION_PERMISO_AUT { get; set; }

        [DataMember]
        public string XID_DERIVACION_PERMISO_AUT { get; set; }

        [DataMember]
        public bool FLG_DOC_ADJUNTO { get; set; }

        [DataMember]
        public string XID_ARCHIVO_EVALUACION_AUT { get; set; }

        [DataMember]
        public string XID_PERMISO_VUELO { get; set; }

    }
}
