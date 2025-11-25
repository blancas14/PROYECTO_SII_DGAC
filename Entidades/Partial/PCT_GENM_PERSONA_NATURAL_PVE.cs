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
    public partial class T_GENM_PERSONA_NATURAL_PVE
    {
        [DataMember]
        public string XID_PERSONA_NATURAL_PVE { get; set; }

        [DataMember]
        public string XID_USUARIO_PVE { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Tipo Documento es obligatorio.")]
        public string XID_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string XID_PAIS { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string USERNAME { get; set; }

        [DataMember]
        public string DESC_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string DESC_PAIS { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        public HttpPostedFileBase XURL_FOTOGRAFIA { get; set; }

        [DataMember]
        public bool FLG_FOTOGRAFIA { get; set; }

        [DataMember]
        public bool FLG_REMOVER_FOTOGRAFIA { get; set; }

        [DataMember]
        public string ID_DOCUMENTO_TUPA { get; set; }
    }
}

