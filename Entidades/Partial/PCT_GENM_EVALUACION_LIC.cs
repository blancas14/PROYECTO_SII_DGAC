using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_EVALUACION_LIC
    {
        public T_GENM_EVALUACION_LIC()
        { }

        [DataMember]
        public string XID_EVALUACION_LIC { get; set; }

        [DataMember]
        public string XID_LICENCIA { get; set; }

        [DataMember]
        public string XID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        public string XID_TIPO_EVALUACION_LIC { get; set; }

        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        public string DES_TIPO_EVALUACION { get; set; }

        [DataMember]
        public string DES_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string TIPO_LICENCIA { get; set; }

        [DataMember]
        public string NUMERO_CERTIFICADO { get; set; }

        [DataMember]
        public string TIPO_EVALUACION { get; set; }

        [DataMember]
        public string XFECHA_EXPEDICION { get; set; }

        [DataMember]
        public string XFECHA_VENCIMIENTO { get; set; }


        [DataMember]
        public string XFECHA_PRORROGA { get; set; }

        [DataMember]
        public string XFECHA_PROX_EVALUACION { get; set; }

        [DataMember]
        public string XFECHA_ACTUALIZACION { get; set; }

        [DataMember]
        public string XFLG_PRORROGA { get; set; }

        [DataMember]
        public string XID_LICENCIA_EVA_MED { get; set; }

        [DataMember]
        public bool FLG_CERTIFICADO { get; set; }

        [DataMember]
        public bool FLG_PERIODO_VENCIMIENTO { get; set; }

        [DataMember]
        public int PERIODO_VENCIMIENTO { get; set; }

        public string XID_VENCIMIENTO_LICENCIA { get; set; }

        public string MOTIVO_ELIMINACION { get; set; }

        [DataMember]
        public string  TIPO_CLASE { get; set; }

        [DataMember]
        public bool DESC_SIT_APTO { get; set; }

        [DataMember]
        public bool FLG_BTN_ACTIVO { get; set; }

        [DataMember]
        [Display(Name = "Fecha de Prorroga de la Evaluación")]
        public string FECHA_NEW_PRORROGA { get; set; }
    }
}
