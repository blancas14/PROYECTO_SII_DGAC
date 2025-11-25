using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_DATOS_INSPECCION_PA : BEPaginacion
    {
        [DataMember]
        public int ID_DATOS_INSPECCION_PA { get; set; }

        [DataMember]
        public int ID_ASIG_INSPECTOR_PA { get; set; }
        
        [DataMember]        
        public int ID_LUGAR_INSP_PA { get; set; }

        [DataMember]
        public int ID_LUGAR_TRAMO { get; set; }

        [DataMember]
        public int ID_AERONAVE_PA { get; set; }

        [DataMember]
        public int ID_PAIS { get; set; }

        [DataMember]
        public int CONTREGISTRO { get; set; }


        [DataMember]        
        [Display(Name = "País")]
        [Required(ErrorMessage = "Debe Ingresar el País")]
        [MaxLength(100, ErrorMessage = "El campo descripción no debe exceder 100 caracteres")]
        [MinLength(3, ErrorMessage = "El campo descrición debe ser mayor a 3 caracteres")]
        public string PAIS { get; set; }

        [DataMember]
        [Display(Name = "Estado Inspeccion")]
        public int ID_ESTADO_INSPECCION_PA { get; set; }

        [DataMember]
        [Display(Name = "Fec. Inicial Inspección")]
        [Required(ErrorMessage = "Debe ingresar la fecha de inicio de la inspección")]
        public DateTime FECHA_INICIO_INSPEC { get; set; }

        [DataMember]
        [Display(Name = "Fec. Final Inspección")]
        [Required(ErrorMessage = "Debe ingresar la fecha de inicio de la inspección")]
        public DateTime FECHA_FIN_INSPEC { get; set; }

        [DataMember]
        [Display(Name = "Fecha de Informe")]
        public DateTime FECHA_INFORME { get; set; }

        [DataMember]
        [Display(Name = "Informe")]
        [Required(ErrorMessage = "Debe ingresar el informe")]
        [MaxLength(100, ErrorMessage = "El campo informe no debe exceder 100 caracteres")]
        [MinLength(3, ErrorMessage = "El campo descrición debe ser mayor a 3 caracteres")]
        public string INFORME { get; set; }

        [DataMember]
        [Display(Name = "Fecha de Certificación Otorgada")]
        public DateTime FECHA_CERT_OTOR { get; set; }

        [DataMember]
        [Display(Name = "Fecha de Vencimiento de Certificado ")]
        public DateTime FECHA_CERT_VENC { get; set; }

        [DataMember]
        [Display(Name = "Fecha de Inspeccion")]
        public DateTime FECHA_INSPECCION { get; set; }

        [DataMember]
        [Display(Name = "Fecha de Inscripcion")]
        public string FECHA_INSCRIPCION { get; set; }

        [DataMember]
        [Display(Name = "Observación")]
        [Required(ErrorMessage = "Debe ingresar la observación")]
        [MaxLength(200, ErrorMessage = "El campo observación no debe exceder 200 caracteres")]
        [MinLength(3, ErrorMessage = "El campo observación debe ser mayor a 3 caracteres")]
        public string OBSERVACION { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        [Display(Name = "Venc. Peso-Bal")]
        public DateTime FEC_VENC_PESO_BAL { get; set; }

        [DataMember]
        [Display(Name = "Venc. Altímero")]
        public DateTime FEC_VENC_ALTIMERO { get; set; }

        [DataMember]
        [Display(Name = "Venc. P Estática")]
        public DateTime FEC_VENC_ESTATICA { get; set; }

        [DataMember]
        [Display(Name = "Venc. Comp-Mag")]
        public DateTime FEC_VENC_COMP_MAG { get; set; }

        [DataMember]
        [Display(Name = "Venc. Velocimetro")]
        public DateTime FEC_VENC_VELOCIMETRO { get; set; }

        [DataMember]
        [Display(Name = "Venc. ATC")]
        public DateTime FEC_VENC_ATC { get; set; }

        [DataMember]
        public string OBS_REG_INSCRIP_ORLC { get; set; }


        [DataMember]
        [Display(Name = "Fec. Cancelacion")]
        public string FEC_CANCELACION { get; set; }

        [DataMember]
        [Display(Name = "Doc. Cancelacion")]
        public string DOC_CANCELACION { get; set; }

    }
}
