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
    public partial class T_MAE_CONTADOR_PLAN_VIGILANCIA
    {
        public int ID_CONTADOR_PLAN_VIGILANCIA { get; set; }

        [Display(Name = "Coordinación")]
        [Required(ErrorMessage = "El campo coordinación año es obligatorio.")]
        public int ID_COORDINACION_TECNICA { get; set; }

        [Display(Name = "Descripción")]
        [Required(ErrorMessage = "El descripción año es obligatorio.")]
        public string DESCRIPCION { get; set; }

        [Display(Name = "Año")]
        [Required(ErrorMessage = "El campo año es obligatorio.")]
        public string ANIO { get; set; }

        [Display(Name = "Número")]
        [Required(ErrorMessage = "El campo número es obligatorio.")]
        public int NUMERO { get; set; }

        [Required(ErrorMessage = "El campo siglas es obligatorio.")]
        [Display(Name = "Sigla")]
        public string SIGLAS { get; set; }

        [Required(ErrorMessage = "El campo abreviatura es obligatorio.")]
        [Display(Name = "Abreviatura")]
        public string ABREVIATURA_COORDINACION { get; set; }

        public string XID_CONTADOR_PLAN_VIGILANCIA { get; set; }

        public string DESC_CT { get; set; }

        [Display(Name = "Coordinación")]
        [Required(ErrorMessage = "El campo coordinación año es obligatorio.")]
        public string XID_COORDINACION_TECNICA { get; set; }
    }
}
