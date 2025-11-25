using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GEND_MARCADOR_TRABAJADOR
    {
        [DataMember]
        public string XID_MARCADOR_TRABAJADOR { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Marcador es obligatorio.")]
        public string XID_MARCADOR_ASISTENCIA { get; set; }

        [DataMember]
        public string XID_TRABAJADOR { get; set; }

        [DataMember]
        public string XID_MTRABAJADOR { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }
    }
}
