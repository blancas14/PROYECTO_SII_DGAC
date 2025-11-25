using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PDGAC_Integrado.Models
{
    public class V_SAVE_CERTIFICACION_OFICIALES
    {
        public string XID_CERTIFICACION_OFICIALES { get; set; }

        [Required(ErrorMessage = "El campo Estado Trámite es obligatorio.")]
        public int ID_ESTADO_CERTI_OFI { get; set; }

        [RequiredIf("ID_ESTADO_CERTI_OFI", 3, ErrorMessage = "El campo Observación es obligatorio.")]
        [MaxLength(4000, ErrorMessage = "El campo Observación no puede superar los 4000 caracteres.")]
        public string OBSERVACION { get; set; }
    }
}