using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_RECLAMO_SERVICIO
    {
        public T_GENM_RECLAMO_SERVICIO() { }

        [DataMember]
        public string XID_RECLAMO_SERVICIO { get; set; }

        [DataMember]
        public string XID_TIPO_REGISTRO_SERVICIO { get; set; }

        [DataMember]
        public string DESC_TIPO_REGISTRO { get; set; }

        [DataMember]
        public string XID_PANEL_SERVICIO { get; set; }

        [DataMember]
        public string TITULO_ESPANOL { get; set; }

        [DataMember]
        public string NOMBRE_NOTIFICADOR { get; set; }

        [DataMember]
        public List<T_GENM_RESPONSABLE_SERVICIO> L_GENM_RESPONSABLE_SERVICIO { get; set; }

    }
}
