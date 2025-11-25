using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PDGAC_IntegradoWCF.DTO
{
    [DataContract]
    [Serializable]
    public class V_GET_RES_EVAL_EXAMEN_WCF
    {
        [DataMember]
        public string DESC_LOCAL_MEDICO { get; set; }

        [DataMember]
        public string NUM_HISTORIA_CLINICA { get; set; }

        [DataMember]
        public string DESC_NACIONALIDAD { get; set; }

        [DataMember]
        public string PAC_FEC_NAC { get; set; }

        [DataMember]
        public string PAC_GRUPO_SANGUINEO { get; set; }

        [DataMember]
        public string PAC_PESO { get; set; }

        [DataMember]
        public string PAC_TALLA { get; set; }

        [DataMember]
        public string DESC_TIPO_CLASE { get; set; }

        [DataMember]
        public string DESC_RESULTADO_EVALUACION { get; set; }

        [DataMember]
        public string DESC_TIPO_MOTIVO_EVA_LIC { get; set; }

        [DataMember]
        public string XFECHA_EVALUACION { get; set; }

        [DataMember]
        public string XFECHA_VENCIMIENTO { get; set; }

        [DataMember]
        public string OBS_EVALUACION { get; set; }

        [DataMember]
        public string DESC_MEDICO_EVALUADOR { get; set; }

        [DataMember]
        public string CARGO_MEDICO { get; set; }

        [DataMember]
        public string FIRMA_DOC { get; set; }

        [DataMember]
        public bool FLG_RECHAZADO { get; set; }
    }
}