using Entidades.Helpers;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GEND_FECHA_TURNO_EXAMEN_PVE
    {
        [DataMember]
        public string XID_FECHA_TURNO_EXAMEN_PVE { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Turno Examen es obligatorio.")]
        public string XID_TURNO_EXAMEN_PVE { get; set; }

        [DataMember]
        public int ID_TIPO_EXAMEN_PVE { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Fecha Evaluación es obligatorio.")]
        [Date("dd/MM/yyyy", ErrorMessage = "El campo Fecha Evaluación no corresponde con una fecha válida.")]
        public string XFECHA_EVALUACION { get; set; }

        [DataMember]
        public string HORA_INICIAL { get; set; }

        [DataMember]
        public int CAPACIDAD { get; set; }
    }
}
