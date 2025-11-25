using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_RESERVA_EXAMEN_PVE
    {
        [DataMember]
        public string XID_RESERVA_EXAMEN_PVE { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Postulante es obligatorio.")]
        public string XID_USUARIO_PVE { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Turno de Examen es obligatorio.")]
        public string XID_TURNO_EXAMEN_PVE { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Evaluación es obligatorio.")]
        public string XID_EVALUACION_PVE { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string XID_TRAMITE_TUPA { get; set; }

        [DataMember]
        public int ID_TIPO_EXAMEN_PVE { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        [MaxLength(10, ErrorMessage = "El campo Fecha Evaluación no puede superar los 10 caracteres.")]
        [RegularExpression("(((0|1)[0-9]|2[0-9]|3[0-1])\\/(0[1-9]|1[0-2])\\/((19|20)\\d\\d))$", ErrorMessage = "El campo Fecha Evaluación no es una fecha válida.")]
        public string XFECHA_EVALUACION { get; set; }

        [DataMember]
        public string HORA_INICIAL { get; set; }

        [DataMember]
        public string DESC_ESTADO_TRAMITE_PVE { get; set; }

        [DataMember]
        public string DESC_EVALUACION_PVE { get; set; }

        [DataMember]
        public string DESC_TIPO_EXAMEN_PVE { get; set; }

        [DataMember]
        public string NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        public string DESC_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string XID_EXAMEN_TEORICO_PVE { get; set; }

        [DataMember]
        public string XID_EVALUACION_COMLING_PVE { get; set; }

        [DataMember]
        public bool FLG_MONITOREO_EXAMEN { get; set; }

        [DataMember]
        public bool FLG_ANULABLE_RESERVA { get; set; }

        [DataMember]
        public bool FLG_USUARIO_INTERNO { get; set; }

        [DataMember]
        public bool FLG_ENVIO_CORREO { get; set; }

        [DataMember]
        public int ID_ESTADO_EXAMEN_PVE { get; set; }

        [DataMember]
        public string CORREO { get; set; }
    }
}
