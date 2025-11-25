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
    public partial class T_GENM_CAMBIO_MATRICULA_PA : BEPaginacion
    {
        [DataMember]
        public int ID_CAMBIO_MATRICULA_PA { get; set; }

        [DataMember]
        public string MATRICULA_ANTERIOR { get; set; }

        [DataMember]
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
        [Display(Name = "Dictamen")]
        [Required(ErrorMessage = "Debe ingresar el dictamen")]
        [MaxLength(50, ErrorMessage = "El campo dictamen no debe exceder 50 caracteres")]
        [MinLength(3, ErrorMessage = "El campo dictamen debe ser mayor a 3 caracteres")]                
        public string DICTAMEN { get; set; }

        [DataMember]
        public int CONTREGISTRO { get; set; }

        [DataMember]
        [Display(Name = "Nº Matricula")]
        [Required(ErrorMessage = "Debe ingresar la matricula")]
        [MaxLength(50, ErrorMessage = "El campo matricula no debe exceder 50 caracteres")]
        [MinLength(3, ErrorMessage = "El campo matricula debe ser mayor a 3 caracteres")]                        
        public string MATRICULA_NUEVA { get; set; }

        [DataMember]
        [Display(Name = "Nº de Titulo")]
        [Required(ErrorMessage = "Debe ingresar el número título")]
        [MaxLength(50, ErrorMessage = "El campo número título no debe exceder 50 caracteres")]
        [MinLength(3, ErrorMessage = "El campo número título debe ser mayor a 3 caracteres")]                        
        public string NRO_TITULO { get; set; }

        [DataMember]
        [Display(Name = "Fecha de Expedición")]
        [Required(ErrorMessage = "Debe ingresar la fecha expedición")]
        public DateTime FECHA_EXPEDICION { get; set; }

        [DataMember]
        [Display(Name = "Tomo")]
        [Required(ErrorMessage = "Debe ingresar el tomo")]
        [MaxLength(50, ErrorMessage = "El campo tomo no debe exceder 50 caracteres")]
        [MinLength(3, ErrorMessage = "El campo tomo debe ser mayor a 3 caracteres")]                        
        public string TOMO { get; set; }

        [DataMember]
        [Display(Name = "Fecha de Vigencia")]
        [Required(ErrorMessage = "Debe ingresar la fecha vigencia")]
        public DateTime FECHA_VIGENCIA { get; set; }

        [DataMember]
        [Display(Name = "Asiento")]
        [Required(ErrorMessage = "Debe ingresar el asiento")]
        [MaxLength(50, ErrorMessage = "El campo asiento no debe exceder 50 caracteres")]
        [MinLength(3, ErrorMessage = "El campo asiento debe ser mayor a 3 caracteres")]                        
        public string ASIENTO { get; set; }

        [DataMember]
        [Display(Name = "Observación")]
        [Required(ErrorMessage = "Debe ingresar la observación")]
        [MaxLength(50, ErrorMessage = "El campo observación no debe exceder 50 caracteres")]
        [MinLength(3, ErrorMessage = "El campo observación debe ser mayor a 3 caracteres")]                                        
        public string OBSERVACION { get; set; }

        [DataMember]
        public int ID_AERONAVE_PA { get; set; }

        [DataMember]
        public int ID_TIPO_CAMBIO_PA { get; set; }

        [DataMember]
        [Display(Name = "Modalidad de Cambio")]
        public int ID_TIPO_CAMBIO_MATRICULA_PA { get; set; }
    }
}
