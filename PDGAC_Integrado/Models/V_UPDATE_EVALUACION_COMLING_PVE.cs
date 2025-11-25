using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using UtilFactoria;

namespace PDGAC_Integrado.Models
{
    public class V_UPDATE_EVALUACION_COMLING_PVE
    {
        [Required(ErrorMessage = "El campo Examen Teorico es obligatorio.")]
        public string XID_EVALUACION_COMLING_PVE { get; set; }

        [EnumDataType(typeof(EnumEventoExamenPve))]
        public int ID_EVENTO_EXAMEN_PVE { get; set; }

        public string COD_EVALUACION_COMLING { get; set; }
    }
}