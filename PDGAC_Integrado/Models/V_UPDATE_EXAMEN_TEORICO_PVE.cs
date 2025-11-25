using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using UtilFactoria;

namespace PDGAC_Integrado.Models
{
    public class V_UPDATE_EXAMEN_TEORICO_PVE
    {
        [Required(ErrorMessage = "El campo Examen Teorico es obligatorio.")]
        public string XID_EXAMEN_TEORICO_PVE { get; set; }

        [EnumDataType(typeof(EnumEventoExamenPve))]
        public int ID_EVENTO_EXAMEN_PVE { get; set; }

        public string COD_EXAMEN_TEORICO { get; set; }
    }
}