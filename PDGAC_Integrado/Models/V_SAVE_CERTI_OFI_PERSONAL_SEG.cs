using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PDGAC_Integrado.Models
{
    public class V_SAVE_CERTI_OFI_PERSONAL_SEG
    {
        public string XID_CERTI_OFI_PERSONAL_SEG { get; set; }

        public string XID_PERSONA_JURIDICA { get; set; }

        [Required(ErrorMessage = "El campo Observación es obligatorio.")]
        [MaxLength(4000, ErrorMessage = "El campo Observación no puede superar los 4000 caracteres.")]
        public string OBSERVACION { get; set; }
    }
}