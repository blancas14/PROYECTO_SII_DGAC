using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_TIP_AUTO_TIP_ACTIV
    {
        public T_GEND_TIP_AUTO_TIP_ACTIV()
        { }

        [DataMember]
        public string XID_TIP_AUTO_TIP_ACTIVI { get; set; }

        [DataMember]
        public string XID_TIPO_AUTORIZACION { get; set; }

        [DataMember]
        public string XID_TIPO_ACTIVIDAD_AUTORIZAC { get; set; }
    }
}
