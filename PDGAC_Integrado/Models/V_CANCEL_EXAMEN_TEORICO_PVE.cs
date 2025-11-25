using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PDGAC_Integrado.Models
{
    public class V_CANCEL_EXAMEN_TEORICO_PVE
    {
        [Required(ErrorMessage = "El campo Examen Teorico es obligatorio.")]
        public string XID_EXAMEN_TEORICO_PVE { get; set; }

        [Required(ErrorMessage = "El campo Motivo es obligatorio.")]
        [MaxLength(4000, ErrorMessage = "El campo Motivo debe ser un tipo de cadena o matriz con una longitud máxima de '4000'.")]
        public string MOTIVO { get; set; }

        public string COD_EXAMEN_TEORICO { get; set; }
    }
}