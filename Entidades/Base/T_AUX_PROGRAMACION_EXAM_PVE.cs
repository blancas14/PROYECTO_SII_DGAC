using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    public class T_AUX_PROGRAMACION_EXAM_PVE
    {
        public T_AUX_PROGRAMACION_EXAM_PVE()
        {
            XIDS_TURNO_EXAMEN_PVE = new List<string>();
        }

        [DataMember]
        public int ID_TIPO_EXAMEN_PVE { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Fecha Desde es obligatorio.")]
        [Date("dd/MM/yyyy", ErrorMessage = "El campo Fecha Desde no corresponde con una fecha válida.")]
        public string XFECHA_EVALUACION_DESDE { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Fecha Hasta es obligatorio.")]
        [Date("dd/MM/yyyy", ErrorMessage = "El campo Fecha Hasta no corresponde con una fecha válida.")]
        public string XFECHA_EVALUACION_HASTA { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        public List<string> XIDS_TURNO_EXAMEN_PVE { get; set; }
    }
}
