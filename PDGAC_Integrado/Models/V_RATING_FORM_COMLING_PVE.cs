using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PDGAC_Integrado.Models
{
    public class V_RATING_FORM_COMLING_PVE
    {
        public string XID_EVALUACION_COMLING_PVE { get; set; }

        [Required(ErrorMessage = "El campo Pronunciacion es obligatorio.")]
        public string PRONUNCIACION { get; set; }

        [Required(ErrorMessage = "El campo Estructura es obligatorio.")]
        public string ESTRUCTURA { get; set; }

        [Required(ErrorMessage = "El campo Examen Teorico es obligatorio.")]
        public string VOCABULARIO { get; set; }

        [Required(ErrorMessage = "El campo Examen Teorico es obligatorio.")]
        public string FLUIDEZ { get; set; }

        [Required(ErrorMessage = "El campo Examen Teorico es obligatorio.")]
        public string COMPRENSION { get; set; }

        [Required(ErrorMessage = "El campo Examen Teorico es obligatorio.")]
        public string INTERACCIONES { get; set; }

        [Required(ErrorMessage = "El campo Resultado Final es obligatorio.")]
        public string RESULTADO_FINAL { get; set; }
    }
}