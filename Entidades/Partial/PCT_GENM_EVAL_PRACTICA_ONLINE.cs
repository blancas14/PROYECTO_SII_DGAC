using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_EVAL_PRACTICA_ONLINE
    {
        public T_GENM_EVAL_PRACTICA_ONLINE() { }

        [DataMember]
        public string XID_EVAL_PRACTICA_ONLINE { get; set; }

        [DataMember]
        public string XID_CONCEPTO_EVAL_PRACTICA { get; set; }

        [DataMember]
        public string XID_SOLICITANTE_EVALUACION { get; set; }

        [DataMember]
        public string XID_ESTADO_SOLICITUD_EVAL { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XFECHA_SOLICITUD { get; set; }

        [DataMember]
        public bool FLAG_RESULT_TRAMITE { get; set; }

        [DataMember]
        public bool OUT_FLG_RESULT { get; set; }

        [DataMember]
        public string OUT_MESSAGE { get; set; }

        [DataMember]
        public string STR_FEC_SOLICITUD { get; set; }

        [DataMember]
        public string DESC_ESTADO { get; set; }

        [DataMember]
        public string XID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public string OBSERVACION_DERIVA { get; set; }

    }
}
