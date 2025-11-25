using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GENM_LOG_ASISTENCIA
    {
        [DataMember]
        public string XID_LOG_ASISTENCIA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Marcador es obligatorio.")]
        public string XID_MARCADOR_ASISTENCIA { get; set; }

        [DataMember]
        public string XFECHA_TIEMPO { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }
    }
}
