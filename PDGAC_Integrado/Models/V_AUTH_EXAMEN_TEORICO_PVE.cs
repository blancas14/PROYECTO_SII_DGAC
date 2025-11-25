using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PDGAC_Integrado.Models
{
    public class V_AUTH_EXAMEN_TEORICO_PVE
    {
        [Required(ErrorMessage = "El campo Examen Teorico es obligatorio.")]
        public string XID_EXAMEN_TEORICO_PVE { get; set; }

        public string DOCUMENTO_RECLAMO { get; set; }

        public int NOTA_ANTERIOR { get; set; }

        [Required(ErrorMessage = "El campo Nota Actual es obligatorio.")]
        public int NOTA_ACTUAL { get; set; }

        [Required(ErrorMessage = "El campo Anotaciones es obligatorio.")]
        [MaxLength(4000, ErrorMessage = "El campo Anotaciones debe ser un tipo de cadena o matriz con una longitud máxima de '4000'.")]
        public string ANOTACIONES { get; set; }
    }
}