using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PDGAC_Integrado.Models
{
    public class V_DECLINE_CERTIFICACION_OFICIALES
    {
        [Required(ErrorMessage = "El campo CERTIFICACIÓN OFICIALES es obligatorio.")]
        public string XID_CERTIFICACION_OFICIALES { get; set; }

        [Required(ErrorMessage = "El campo OBSERVACIÓN es obligatorio.")]
        [MaxLength(4000, ErrorMessage = "El campo OBSERVACIÓN debe ser un tipo de cadena o matriz con una longitud máxima de '4000'.")]
        public string OBSERVACION { get; set; }
    }
}