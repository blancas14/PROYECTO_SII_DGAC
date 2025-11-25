using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PDGAC_Integrado.Models
{
    public class V_RPT_ESTADISTICA_ANUAL
    {
        [Required(ErrorMessage = "El campo Año es obligatorio.")]
        public string XID_ANO { get; set; }
        public string XID_MES { get; set; }
    }
}