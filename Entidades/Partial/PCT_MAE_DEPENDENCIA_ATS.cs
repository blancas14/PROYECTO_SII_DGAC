using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_DEPENDENCIA_ATS
    {
        public T_MAE_DEPENDENCIA_ATS() { }

        [DataMember]
        public string XID_DEPENDENCIA_ATS { get; set; }
    }
}
