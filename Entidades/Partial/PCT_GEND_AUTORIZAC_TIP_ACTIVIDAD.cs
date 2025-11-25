using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_AUTORIZAC_TIP_ACTIVIDAD
    {
        public T_GEND_AUTORIZAC_TIP_ACTIVIDAD()
        { }

        [DataMember]
        public string XID_TIP_AUTO_TIP_ACTIVI { get; set; }

        [DataMember]
        public string XID_AUTORIZACION { get; set; }

        [DataMember]
        public string XID_TIPO_ACTIVIDAD_AUTORIZAC { get; set; }
    }
}
