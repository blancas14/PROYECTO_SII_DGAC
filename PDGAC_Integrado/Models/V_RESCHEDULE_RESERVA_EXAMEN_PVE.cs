using System.ComponentModel.DataAnnotations;

namespace PDGAC_Integrado.Models
{
    public class V_RESCHEDULE_RESERVA_EXAMEN_PVE
    {
        [Required(ErrorMessage = "Reserva no encontrada")]
        public string XID_RESERVA_EXAMEN_PVE { get; set; }

        [Required(ErrorMessage = "El campo Turno es obligatorio.")]
        public string XID_TURNO_EXAMEN_PVE { get; set; }

        [Required(ErrorMessage = "El campo Fecha Evaluacion es obligatorio.")]
        public string XFECHA_EVALUACION { get; set; }

        public bool FLG_ENVIO_CORREO { get; set; }
    }
}