using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_DESIGNACION_REUNION
    {
        public T_GEND_DESIGNACION_REUNION(){}

        [DataMember]
        public string XID_DESIGNACION_REUNION { get; set; }

        [DataMember]
        public string XID_CERTIF_REUNINES { get; set; }

        [DataMember]
        public string XID_INSPECTOR { get; set; }

        [DataMember]
        public string XID_PROCESO_CERTIFICACION { get; set; }

        [DataMember]
        public string XID_CERTIFICACION { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string RUC { get; set; }

        [DataMember]
        public string DESC_GIRO { get; set; }

        [DataMember]
        public string STR_RAP { get; set; }

        [DataMember]
        public string FEC_INICIO_PROCESO { get; set; }

        [DataMember]
        public string ORDEN_FASE { get; set; }

        [DataMember]
        public bool FLG_RESUELTO { get; set; }

        [DataMember]
        public string FEC_RESPUESTA { get; set; }

        [DataMember]
        public string STR_FEC_DESIGNACION { get; set; }

        [DataMember]
        public string XID_ESTADO_RESPUESTA_REUNION { get; set; }

        [DataMember]
        public List<T_MAE_ESTADO_RESPUESTA_REUNION> l_T_Mae_EstadoRespuesta { get; set; }

        [DataMember]
        public string DESC_ESTADO_RESPUESTA { get; set; }

    }
}
