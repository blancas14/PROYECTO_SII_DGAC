using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_SOLICITANTE_EVALUACION
    {
        public T_GENM_SOLICITANTE_EVALUACION() { }

        [DataMember]
        public string XID_SOLICITANTE_EVALUACION { get; set; }

        [DataMember]
        public string XID_HPERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_PAIS { get; set; }

        [DataMember]
        public string XID_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string XID_PAIS_SOLI { get; set; }

        [DataMember]
        public int ID_TIPO_LICENCIA_ANTERIOR { get; set; }

        [DataMember]
        public string XID_TIPO_TRAMITE { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        public string XFEC_NACIMIENTO { get; set; }

        [DataMember]
        public string DESC_PAIS { get; set; }

        [DataMember]
        public string APELLIDO_SOLICITANTE { get; set; }

        [DataMember]
        public string DESC_TDOCUMENTO { get; set; }

        [DataMember]
        public string DESC_PAIS_SOLI { get; set; }

        [DataMember]
        public string XID_NACIONALIDAD { get; set; }

        [DataMember]
        public string DESC_NACIONALIDAD { get; set; }

        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public bool FLAG_RESULT { get; set; }

        [DataMember]
        public string MESSAGE { get; set; }

        [DataMember]
        public string XID_TIPO_DOCUMENTO_LIC { get; set; }

        [DataMember]
        public string NUM_DOCUMENTO_LIC { get; set; }

        [DataMember]
        public string XID_EVAL_PRACTICA_ONLINE { get; set; }

        [DataMember]
        public string XFECH_SOLICITUD { get; set; }

        [DataMember]
        public int ID_ESTADO_SOLICITUD_EVAL { get; set; }

        [DataMember]
        public string DESC_TRAMITE { get; set; }

        [DataMember]
        public string FLG_TRAMITE { get; set; }

        [DataMember]
        public string FLG_DERIVADO { get; set; }

        [DataMember]
        public string FLG_PROGRAMADO { get; set; }

        [DataMember]
        public string FLG_INSPECCIONADO { get; set; }

        [DataMember]
        public int ID_SITUACION_EVAL_PRACTICA { get; set; }

        [DataMember]
        public bool FLG_CARGO { get; set; }

    }
}
