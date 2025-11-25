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
    public partial class T_GEND_CATEGORIA_ENCABEZADO
    {
        [DataMember]
        public string XID_CATEGORIA_ENCABEZADO { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo categoría es obligatorio.")]
        public string XID_CATEGORIA_PVE { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo encabezado es obligatorio.")]
        public string XID_ENCABEZADO_PVE { get; set; }
        
        [DataMember]
        public string COD_CATEGORIA { get; set; }

        [DataMember]
        public string DESC_CATEGORIA { get; set; }

        [DataMember]
        public String DESC_ENCABEZADO { get; set; }

        [DataMember]
        public int NOTA_APROBATORIA { get; set; }

        [DataMember]
        public string ANOTACION { get; set; }

        [DataMember]
        public string XFECHA_PUBLICACION { get; set; }

        [IgnoreDataMember]
        public HttpPostedFileBase XURL_IMAGEN_FIGURA { get; set; }

        [DataMember]
        public bool FLG_IMAGEN_FIGURA { get; set; }

        [DataMember]
        public bool FLG_REMOVER_IMAGENES { get; set; }
    }
}
