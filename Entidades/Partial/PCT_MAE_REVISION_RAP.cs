using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_REVISION_RAP
    {
        public T_MAE_REVISION_RAP() { }

        [DataMember]
        public string XID_REVISION_RAP { get; set; }
    }
}
