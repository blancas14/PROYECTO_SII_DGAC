using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_RESPONSABLE_SERVICIO
    {
        public T_GENM_RESPONSABLE_SERVICIO() { }

        [DataMember]
        public string XID_RESPONSABLE_SERVICIO { get; set; }

        [DataMember]
        public string XID_TIPO_REGISTRO_SERVICIO { get; set; }

        [DataMember]
        public string XID_USUARIO { get; set; }

        [DataMember]
        public string XID_PANEL_SERVICIO { get; set; }

        [DataMember]
        public string NOMBRE_RESPONSABLE { get; set; }

        [DataMember]
        public string DESC_SERVICIO { get; set; }

        [DataMember]
        public string DESC_ATENCION { get; set; }
    }
}
