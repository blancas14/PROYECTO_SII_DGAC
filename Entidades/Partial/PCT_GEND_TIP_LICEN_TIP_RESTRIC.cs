using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_TIP_LICEN_TIP_RESTRIC
    {
        public T_GEND_TIP_LICEN_TIP_RESTRIC() { }

        [DataMember]
        public string XID_TIPO_LICENCIA  { get; set; }

        [DataMember]
        public string XID_TIPO_RESTRICCION { get; set; }
    }
}
