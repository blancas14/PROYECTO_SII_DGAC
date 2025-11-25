using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_SUSPENCION_LICENCIA
    {
        [DataMember]
        public string XID_SUSPENCION_LICENCIA { get; set; }

        [DataMember]
        public string XID_LICENCIA { get; set; }
    }
}
