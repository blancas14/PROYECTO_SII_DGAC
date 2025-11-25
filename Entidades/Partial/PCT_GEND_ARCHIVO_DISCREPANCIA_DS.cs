using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public partial class T_GEND_ARCHIVO_DISCREPANCIA_DS
    {
        [DataMember]
        public string XID_ARCHIVO_DISCREPANCIA_DS { get; set; }
        [DataMember]
        public string XID_DISCREPANCIA { get; set; }
        [DataMember]
        public string XID_INSPECCION { get; set; }
        [DataMember]
        public string XID_ACTIVIDAD_DS { get; set; }
        [DataMember]
        public string XID_TIPO_ACTIVIDAD_DS { get; set; }
        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        public byte[] REPORTE_PDF { get; set; }

        public HttpPostedFileBase[] file_archivo { get; set; }

        [DataMember]
        public string XID_XARCHIVO { get; set; }

        [DataMember]
        public string FLG_ARCHIVO { get; set; }

        [DataMember]
        public int ID_INSPECCION_LISTA_DSA { get; set; }

        [DataMember]
        public int ID_CONTENIDO_LISTA_DSA { get; set; }
    }
}
