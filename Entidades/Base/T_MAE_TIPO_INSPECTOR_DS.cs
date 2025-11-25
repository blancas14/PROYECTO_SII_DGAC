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
    public partial class T_MAE_TIPO_INSPECTOR_DS : BEPaginacion
    {
        [DataMember]
        public int ID_TIPO_INSPECTOR_DS { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        [Display(Name = "Descripción")]
        [Required(ErrorMessage = "Debe Ingresar la descripción")]
        [MaxLength(100, ErrorMessage = "El campo descripción no debe exceder 100 caracteres")]
        [MinLength(3, ErrorMessage = "El campo descrición debe ser mayor a 3 caracteres")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [Display(Name = "Abreviatura ")]
        [Required(ErrorMessage = "Debe Ingresar la abreviatura")]
        [MaxLength(100, ErrorMessage = "El campo abreviatura no debe exceder 100 caracteres")]
        [MinLength(3, ErrorMessage = "El campo abreviatura debe ser mayor a 3 caracteres")]
        public string DESCRIPCION_CORTA { get; set; }

     
        [DataMember]
        [Display(Name = "Activo?")]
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
