using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public partial class T_AUX_CONFIGURACION_CERTI_OFI
    {
        [DataMember]
        public string XID_CONFIGURACION_CERTI_OFI { get; set; }

        [DataMember]
        public HttpPostedFileBase ADJUNTO_CONFIG_CERTI_OFI { get; set; }
    }
}
