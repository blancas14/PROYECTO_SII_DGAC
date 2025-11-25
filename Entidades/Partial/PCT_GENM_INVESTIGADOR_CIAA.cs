using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public partial class T_GENM_INVESTIGADOR_CIAA
    {
        [DataMember]
        [Display(Name = "Investigador")]
        public string XID_INVESTIGADOR_CIAA { get; set; }

        [DataMember]
        [Display(Name = "Trabajador")]
        [Required(ErrorMessage = "El campo trabajador es obligatorio.")]
        public string XID_TRABAJADOR { get; set; }

        [DataMember]
        public string CODIGO_TRABAJADOR { get; set; }

        [DataMember]
        [Display(Name = "Nombre Completo")]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        public string NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        public string DIRECCION_MTC { get; set; }

        [DataMember]
        public string COORDINACION_TECNICA { get; set; }

        [DataMember]
        public string CARGO { get; set; }

        [DataMember]
        public string CORREO { get; set; }

        [DataMember]
        public string TELEFONO { get; set; }

        [DataMember]
        public HttpPostedFileBase FILE_ARCHIVO_FOTO { get; set; }

        [DataMember]
        public HttpPostedFileBase FILE_ARCHIVO_FIRMA { get; set; }
    }
}
