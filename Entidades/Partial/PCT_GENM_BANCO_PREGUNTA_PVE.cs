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
    public partial class T_GENM_BANCO_PREGUNTA_PVE
    {
        [DataMember]
        public string XID_BANCO_PREGUNTA_PVE { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Tema es obligatorio.")]
        public string XID_TEMA_PVE { get; set; }

        [DataMember]
        public HttpPostedFileBase XURL_FOTOGRAFIA { get; set; }

        [DataMember]
        public string COD_TEMA { get; set; }

        [DataMember]
        public bool FLG_REMOVER_FOTOGRAFIA { get; set; }

        [DataMember]
        public bool FLG_FOTOGRAFIA { get; set; }
    }
}
