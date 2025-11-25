using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PDGAC_Integrado.Models
{
    public class V_CANCEL_EVALUACION_COMLING_PVE
    {
        [Required(ErrorMessage = "El campo Evaluación Teorico es obligatorio.")]
        public string XID_EVALUACION_COMLING_PVE { get; set; }

        //[Required(ErrorMessage = "El campo Motivo es obligatorio.")]
        [MaxLength(4000, ErrorMessage = "El campo Motivo no debe contener más de 4000 caracteres.")]
        public string MOTIVO { get; set; }

        public string COD_EVALUACION_COMLING { get; set; }
    }
}