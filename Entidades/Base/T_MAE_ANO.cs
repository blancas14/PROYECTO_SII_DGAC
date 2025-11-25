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
    public partial class T_MAE_ANO : BEPaginacion
    {
        [DataMember]
        public int ID_ANO { get; set; }
        [DataMember]
        [Display(Name = "Año")]
        [RegularExpression("^[0-9]+$", ErrorMessage = "Año: Ingrese solo números")]
        [Required(ErrorMessage = "Debe ingresar el Año")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string NOM_ANIO { get; set; }

        [DataMember]
        [Display(Name = "Descripción año")]
        [Required(ErrorMessage = "Debe ingresar la descripción del año")]
        public string DESC_ANIO { get; set; }

        
        [DataMember]
        [Display(Name = "Descripción decenio")]
        [Required(ErrorMessage = "Debe ingresar la descripción del decenio")]
        public string DESC_DECENIO { get; set; }
                
        [DataMember]
        [Display(Name = "Color")]
        [Required(ErrorMessage = "Debe ingresar el color")]
        public string COLOR { get; set; }

        [DataMember]
        public bool FLG_CIERRE { get; set; }

        [Display(Name = "Estado")]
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
