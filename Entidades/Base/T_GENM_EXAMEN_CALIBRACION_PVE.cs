using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_EXAMEN_CALIBRACION_PVE
    {
        [DataMember]
        public int ID_EXAMEN_CALIBRACION_PVE { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Descripción es obligatorio.")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string CONTENIDO { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Nro. Total de Preguntas es obligatorio.")]
        public int NRO_TOTAL_PREGUNTA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Max. de Intentos es obligatorio.")]
        public int NRO_MAX_INTENTO { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Nota Aprobatoria es obligatorio.")]
        public int NOTA_APROBATORIA { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }
    }
}
