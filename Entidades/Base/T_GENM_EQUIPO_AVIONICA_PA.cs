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
    public partial class T_GENM_EQUIPO_AVIONICA_PA
    {
        [DataMember]
        public int ID_EQUIPO_AVIONICA_PA { get; set; }

        [DataMember]
        public int ID_AERONAVE_PA { get; set; }

        [DataMember]
        [Display(Name = "Código de Asignación de Direcciones")]
        [Required(ErrorMessage = "Debe Ingresar el código de asignación de direcciones")]
        [MaxLength(100, ErrorMessage = "El campo código de asignación de serie no debe exceder 100 caracteres")]
        [MinLength(3, ErrorMessage = "El campo código de asignación de parte de serie debe ser mayor a 3 caracteres")]
        public string CODIGO_ASIGNACION_DIRECCIONES { get; set; }

        [DataMember]
        [Display(Name = "ELT 406 MHz. Codificación")]
        [Required(ErrorMessage = "Debe Ingresar el campo de ELT 406 MHz")]
        public string ELT_CODIFICACION { get; set; }

        [DataMember]
        [Display(Name = "VHF Comunicaciones, Modelo")]
        [Required(ErrorMessage = "Debe Ingresar el campo de VHF Comunicaciones")]
        public string VHF_COMUNICACION { get; set; }

        [DataMember]
        [Display(Name = "VHF Rango de Frecuencia")]
        [Required(ErrorMessage = "Debe Ingresar el campo VHF rango de frecuencia")]
        public string VHF_RANGO_FRECUENCIA_INI { get; set; }

        [DataMember]
        [Display(Name = "HF Comunicaciones, Modelo")]
        [Required(ErrorMessage = "Debe Ingresar el campo de HF Comunicaciones")]
        public string HF_COMUNICACION { get; set; }

        [DataMember]
        [Display(Name = "HF Rango de Frecuencia")]
        [Required(ErrorMessage = "Debe Ingresar el campo HF rango de frecuencia")]
        public string HF_RANGO_FRECUENCIA_INI { get; set; }

        [DataMember]
        [Display(Name = "VOR/ILS Modelo")]
        [Required(ErrorMessage = "Debe Ingresar el campo de VOR/ILS")]
        public string VOR_ILS { get; set; }

        [DataMember]
        [Display(Name = "VOR/ILS Rango de Frecuencia")]
        [Required(ErrorMessage = "Debe Ingresar el campo VOR/ILS Rango de Frecuencia")]
        public string VOR_ILS_RANGO_FRECUENCIA_INI { get; set; }

        [DataMember]
        [Display(Name = "ADF Modelo")]
        [Required(ErrorMessage = "Debe Ingresar el campo de ADF")]
        public string ADF { get; set; }

        [DataMember]
        [Display(Name = "ADF Rango de Frecuencia")]
        [Required(ErrorMessage = "Debe Ingresar el campo ADF rango de frecuencia")]
        public string ADF_RANGO_FRECUENCIA_INI { get; set; }

        [DataMember]
        [Display(Name = "Otro")]
        public string OTRO { get; set; }

        [DataMember]
        public int ID_UNIDAD_MEDIDA_VHF { get; set; }

        [DataMember]
        public int ID_UNIDAD_MEDIDA_HF { get; set; }

        [DataMember]
        public int ID_UNIDAD_MEDIDA_VOR { get; set; }

        [DataMember]
        public int ID_UNIDAD_MEDIDA_ADF { get; set; }

        [DataMember]
        public string VHF_RANGO_FRECUENCIA_FIN { get; set; }
        [DataMember]
        public string HF_RANGO_FRECUENCIA_FIN { get; set; }
        [DataMember]
        public string VOR_ILS_RANGO_FRECUENCIA_FIN { get; set; }
        [DataMember]
        public string ADF_RANGO_FRECUENCIA_FIN { get; set; }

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
    }
}
