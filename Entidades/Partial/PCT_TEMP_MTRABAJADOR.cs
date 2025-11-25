using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_TEMP_MTRABAJADOR
    {
        [DataMember]
        public string XID_T_MTRABAJADOR { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Marcador es obligatorio.")]
        public string XID_MARCADOR_ASISTENCIA { get; set; }
    }
}
