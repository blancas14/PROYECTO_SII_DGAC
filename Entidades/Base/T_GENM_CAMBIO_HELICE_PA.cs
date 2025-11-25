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
    public partial class T_GENM_CAMBIO_HELICE_PA : BEPaginacion
    {
        [DataMember]
        public int ID_CAMBIO_HELICE_PA { get; set; }

        [DataMember]
        public int ID_AERONAVE_PA { get; set; }

        [DataMember]
        public string ITEM { get; set; }

        [DataMember]
        public int CONTREGISTRO { get; set; }

        [DataMember]
        public int ID_HELICES_PA { get; set; }
        
        [DataMember]
        [Display(Name = "Serie Anterior")]
        [Required(ErrorMessage = "Debe ingresar la serie anterior")]
        [MaxLength(50, ErrorMessage = "El campo serie anterior no debe exceder 50 caracteres")]
        [MinLength(3, ErrorMessage = "El campo serie anterior debe ser mayor a 3 caracteres")]
        public string NUMERO_SERIE_ANTERIOR { get; set; }

        [DataMember]
        [Display(Name = "Serie Actual")]
        [Required(ErrorMessage = "Debe ingresar la serie actual")]
        [MaxLength(50, ErrorMessage = "El campo serie actual no debe exceder 50 caracteres")]
        [MinLength(3, ErrorMessage = "El campo serie actual debe ser mayor a 3 caracteres")]
        public string NUMERO_SERIE_NUEVO { get; set; }
        
        [DataMember]
        [Display(Name = "Documento Cambio")]
        [Required(ErrorMessage = "Debe ingresar el documento cambio")]
        [MaxLength(50, ErrorMessage = "El campo documento cambio no debe exceder 50 caracteres")]
        [MinLength(3, ErrorMessage = "El campo documento cambio debe ser mayor a 3 caracteres")]
        public string DOCUMENTO_CAMBIO { get; set; }

        [DataMember]
        [Display(Name = "Observación")]
        [Required(ErrorMessage = "Debe ingresar la observación")]
        [MaxLength(50, ErrorMessage = "El campo observación no debe exceder 50 caracteres")]
        [MinLength(3, ErrorMessage = "El campo observación debe ser mayor a 3 caracteres")]                                                
        public string OBSERVACION { get; set; }

        [DataMember]
        [Display(Name = "Fecha de Documento")]
        [Required(ErrorMessage = "Debe ingresar la fecha documento")]
        public DateTime FECHA_DOCUMENTO { get; set; }

        [DataMember]
        [Display(Name = "Fecha Cambio Helice")]
        [Required(ErrorMessage = "Debe ingresar la fecha cambio de helice")]
        public DateTime FECHA_CAMBIO_HELICE { get; set; }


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
    }
}
