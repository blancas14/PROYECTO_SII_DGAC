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
    public partial class T_MAE_MODELO_TIPO_AERONAVE_PA : BEPaginacion
    {
        [DataMember]
        public Int32 ID_MODELO_TIPO_AERONAVE_PA { get; set; }
        
        [DataMember]
        public Int32 ID_TIPO_AERONAVE_PA { get; set; }

        [DataMember]
        public int ID_FABRICANTE_PA { get; set; }
        
        [DataMember]
        [Display(Name = "Descripción")]
        [Required(ErrorMessage = "Debe Ingresar la Descripción")]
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
