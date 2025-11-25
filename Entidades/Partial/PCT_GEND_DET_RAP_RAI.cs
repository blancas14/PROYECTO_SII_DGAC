using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_DET_RAP_RAI
    {
        public T_GEND_DET_RAP_RAI() { }

        [DataMember]
        public string XID_DET_RAP_RAI { get; set; }
    }
}
