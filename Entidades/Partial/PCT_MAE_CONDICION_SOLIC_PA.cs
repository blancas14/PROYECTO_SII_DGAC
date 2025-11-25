using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_CONDICION_SOLIC_PA
    {
        public T_MAE_CONDICION_SOLIC_PA() { }
        [DataMember]
        public string XCONDICION_SOLIC_PA { get; set; }
    }
}
