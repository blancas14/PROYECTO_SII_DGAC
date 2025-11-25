using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_CORREO_PROCESO_DGAC
    {
        public T_GEND_CORREO_PROCESO_DGAC() { }

        [DataMember]
        public string XID_CORREO_PROCESO_DGAC { get; set; }

        [DataMember]
        public string XID_PROCESO_DGAC { get; set; }

        [DataMember]
        public string DESTINATARIO { get; set; }

        [DataMember]
        public string DESTINATARIO_COPIA { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public int ID_PERSONA_NATURAL { get; set; }
    }
}
