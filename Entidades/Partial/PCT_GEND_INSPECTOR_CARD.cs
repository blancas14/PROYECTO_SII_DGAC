using Entidades.Helpers;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Web;

namespace Entidades
{
    public partial class T_GEND_INSPECTOR_CARD
    {
        [DataMember]
        public string XID_INSPECTOR_CARD { get; set; }

        [DataMember]
        public string XID_INSPECTOR_DGAC { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Fecha Emisión es obligatorio.")]
        [MaxLength(10, ErrorMessage = "El campo Fecha Emisión no debe contener más de 10 caracteres.")]
        [Date("dd/MM/yyyy", ErrorMessage = "El campo Fecha Emisión no corresponde con una fecha válida.")]
        [DataColumn("Fecha de Emisión", Order = 10)]
        public string XFECHA_EMISION { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Vigencia Hasta es obligatorio.")]
        [MaxLength(10, ErrorMessage = "El campo Vigencia Hasta no debe contener más de 10 caracteres.")]
        [Date("dd/MM/yyyy", ErrorMessage = "El campo Vigencia Hasta no corresponde con una fecha válida.")]
        [DataColumn("Fecha de Vigencia", Order = 8)]
        public string XFECHA_VIGENCIA { get; set; }

        [DataMember]
        public string XFECHA_DEVOLUCION { get; set; }

        [DataMember]
        [DataColumn("Apellidos y Nombres", Order = 3)]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        public bool FLG_VIGENTE { get; set; }

        [DataMember]
        [AllowedExtensions(new string[] { ".jpg", ".png" }, ErrorMessage = "El campo Fotografia debe tener una de las siguientes extensiones: .jpg, .png.")]
        [MaxFileSize(5 * 1024 * 1024, ErrorMessage = "El campo Fotografia debe ser menor de 5MB.")]
        public HttpPostedFileBase XURL_FOTOGRAFIA { get; set; }

        [DataMember]
        [DataColumn("N° Registro de Credencial", Order = 2)] 
        public string XCOD_INSPECTOR_CARD { get; set; }

        [DataMember]
        [DataColumn("Versión", Order = 7)]
        public string DESC_TRAMITE_INSPECTOR_CARD { get; set; }

        [DataMember]
        [DataColumn("Estado", Order = 11)]
        public string DESC_ESTADO_INSPECTOR_CARD { get; set; }

        [DataMember]
        [DataColumn("Tipo de Fecha", Order = 9)]
        public string DESC_TIPO_FECHA { get; set; }

        [DataMember]
        public string XFECHA_DESDE {  get; set; }

        [DataMember]
        public string XFECHA_HASTA { get; set; }

        [DataMember]
        [DataColumn("N°", Order = 1)]
        public int RNUM { get; set; }

        [DataMember]
        public bool FLG_VENCIDO { get; set; }

        [DataMember]
        public bool FLG_RECORTADO { get; set; }
    }
}
