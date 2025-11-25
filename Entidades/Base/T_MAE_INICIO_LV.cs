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
    public partial class T_MAE_INICIO_LV
    {
        public int ID_INICIO_LV { get; set; }

        public int ID_COORDINACION_TECNICA { get; set; }

        [Display(Name = "Año")]
        [Required(ErrorMessage = "El campo año es obligatorio.")]
        public string DESC_ANIO { get; set; }

        [Display(Name = "Mes")]
        [Required(ErrorMessage = "El campo mes es obligatorio.")]
        public string DESC_MES { get; set; }
        [Required(ErrorMessage = "El campo día es obligatorio.")]

        [Display(Name = "Día")]
        public string DESC_DIA { get; set; }
        
        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        public DateTime FEC_REG { get; set; }

        public int ID_USUARIO_REG { get; set; }

        public DateTime FEC_ACT { get; set; }

        public int ID_USUARIO_ACT { get; set; }
                
    }
}
