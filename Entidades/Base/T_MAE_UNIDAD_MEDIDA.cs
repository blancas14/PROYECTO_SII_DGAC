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
    public partial class T_MAE_UNIDAD_MEDIDA :BEPaginacion
    {
        [DataMember]
        public int ID_UNIDAD_MEDIDA { get; set; }

        [DataMember]
        public int ID_TIPO_UNIDAD_MEDIDA { get; set; }

        [DataMember]
        [Display(Name = "Unidad Medida")]
        [Required(ErrorMessage = "Debe ingresar la unidad de medida")]
        [MaxLength(50, ErrorMessage = "El campo descripción no debe exceder 50 caracteres")]
        [MinLength(2, ErrorMessage = "El campo descrición debe ser mayor a 1 caracter")]
        public string UNI_MEDIDA { get; set; }

        [DataMember]
        [Display(Name = "Descripción")]
        [Required(ErrorMessage = "Debe ingresar la descripción")]
        [MaxLength(50, ErrorMessage = "El campo descripción no debe exceder 50 caracteres")]
        [MinLength(3, ErrorMessage = "El campo descrición debe ser mayor a 3 caracteres")]
        public string DESCRIPCION { get; set; }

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
