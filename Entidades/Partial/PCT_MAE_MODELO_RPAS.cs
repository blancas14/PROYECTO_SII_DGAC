using Entidades.Helpers;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Web;

namespace Entidades
{
    public partial class T_MAE_MODELO_RPAS
    {
        [DataMember]
        public string XID_MODELO_RPAS { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Marca es obligatorio.")]
        public string XID_MARCA_RPAS { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo País de fabricación es obligatorio.")]
        public string XID_PAIS { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Tipo de motores es obligatorio.")]
        public string XID_TIPO_MOTOR_RPAS { get; set; }

        [DataMember]
        public string DESC_MARCA_RPAS { get; set; }

        [DataMember]
        public string DESC_PAIS { get; set; }

        [DataMember]
        public string DESC_TIPO_MOTOR_RPAS { get; set; }

        [DataMember]
        [AllowedExtensions(new string[] { ".pdf" }, ErrorMessage = "El campo Manual de operación del RPAS debe ser un archivo de tipo: pdf.")]
        [MaxFileSize(100 * 1024 * 1024, ErrorMessage = "El campo Manual de operación del RPAS debe ser menor de 100 MB.")]
        public HttpPostedFileBase XURL_MAN_OPERACION { get; set; }
    }
}
