using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PDGAC_Integrado.Models
{
    public class V_RPT_CERTI_OFI_EMPRESA_ADMIN
    {
        [Required(ErrorMessage = "El campo Empresa Aeronáutica es obligatorio.")]
        public string XID_PERSONA_JURIDICA { get; set; }

        public string XID_RAP_CERTI_OFI { get; set; }

        public string XID_CIUDAD { get; set; }

        public string XFECHA_EXPEDICION_DESDE { get; set; }

        public string XFECHA_EXPEDICION_HASTA { get; set; }

        public bool FLG_VIGENTE { get; set; }
    }
}