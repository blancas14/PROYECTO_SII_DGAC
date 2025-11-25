using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_TIP_HABIL_TIP_EVALU_LIC
    {
        public T_GEND_TIP_HABIL_TIP_EVALU_LIC() { }

        [DataMember]
        public string XID_TIP_HABIL_TIP_EVALU_LIC { get; set; }

        [DataMember]
        public string XID_TIPO_HABILITACION_LIC { get; set; }

        [DataMember]
        public string XID_TIPO_EVALUACION_LIC { get; set; }
    }
}
