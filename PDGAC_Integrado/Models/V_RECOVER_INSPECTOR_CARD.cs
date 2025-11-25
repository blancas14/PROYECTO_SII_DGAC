using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PDGAC_Integrado.Models
{
    public class V_RECOVER_INSPECTOR_CARD
    {
        public string XID_INSPECTOR_DGAC { get; set; }

        public string XID_INSPECTOR_CARD { get; set; }

        public int COD_INSPECTOR_CARD { get; set; }

        public string NOMBRE_COMPLETO { get; set; }

        [Required(ErrorMessage = "El campo Comentario es obligatorio.")]
        [MaxLength(500, ErrorMessage = "El campo Comentario no debe contener más de 500 caracteres.")]
        public string COMENTARIO { get; set; }
    }
}