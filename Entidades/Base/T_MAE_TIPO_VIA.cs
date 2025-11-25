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
    public partial class T_MAE_TIPO_VIA : BEPaginacion
    {
        [DataMember]
        public int ID_TIPO_VIA { get; set; }

        [DataMember]
        [Display(Name = "Descripción")]
        [Required(ErrorMessage = "Debe Ingresar la descripción del tipo de vía")]
        [MaxLength(100, ErrorMessage = "El campo descripción no debe exceder 100 caracteres")]
        [MinLength(3, ErrorMessage = "El campo descrición debe ser mayor a 3 caracteres")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [Display(Name = "Nomenclatura")]
        [Required(ErrorMessage = "Debe Ingresar la nomenclatura del tipo de vía")]
        [MaxLength(10, ErrorMessage = "El campo nomenclatura no debe exceder 10 caracteres")]
        [MinLength(2, ErrorMessage = "El campo nomenclatura debe ser mayor a 1 caracter")]
        public string NOMENCLATURA { get; set; }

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
