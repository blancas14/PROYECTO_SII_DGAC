using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_ANO
    {
        public T_MAE_ANO() { }

        [DataMember]
        public string XANO { get; set; }

        [DataMember]
        public T_MAE_CIERRE_PV o_T_MAE_CIERRE_PV { get; set; }
    }
}
