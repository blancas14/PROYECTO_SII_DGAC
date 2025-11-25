using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_PV_TIPO_AMBITO
    {
        public T_MAE_PV_TIPO_AMBITO() { }

        [DataMember]
        public string XID_PV_TIPO_AMBITO { get; set; }
    }
}
