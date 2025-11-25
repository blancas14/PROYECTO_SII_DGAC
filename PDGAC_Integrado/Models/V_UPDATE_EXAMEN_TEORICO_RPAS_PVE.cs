using System.ComponentModel.DataAnnotations;
using UtilFactoria;

namespace PDGAC_Integrado.Models
{
    public class V_UPDATE_EXAMEN_TEORICO_RPAS_PVE
    {
        [Required(ErrorMessage = "El campo Examen Teorico es obligatorio.")]
        public string XID_EXAMEN_TEORICO_RPAS_PVE { get; set; }

        [EnumDataType(typeof(EnumEventoExamenPve))]
        public int ID_EVENTO_EXAMEN_PVE { get; set; }

        public string COD_EXAMEN_TEORICO_RPAS { get; set; }
    }
}