using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PDGAC_Integrado.Models
{
    public class V_RPT_PREG_OP_TEMA
    {
        [Required(ErrorMessage = "El campo Tema es obligatorio.")]
        public string XID_TEMA_PVE { get; set; }

        public bool FLG_RPT_CON_RESPUESTA { get; set; }
    }
}