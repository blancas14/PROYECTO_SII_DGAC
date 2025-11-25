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
    public partial class T_MAE_ROL_PREGUNTA_PVE
    {
        [DataMember]
        public string XID_ROL_PREGUNTA_PVE { get; set; }

        [DataMember]
        public HttpPostedFileBase XURL_IMAGEN { get; set; }

        [DataMember]
        public bool FLG_IMAGEN { get; set; }
    }
}
