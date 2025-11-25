using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_EXPEDIENTE_LIC
    {
        public T_MAE_TIPO_EXPEDIENTE_LIC() { }

        [DataMember]
        public string XID_TIPO_EXPEDIENTE_LIC { get; set; }
    }
}
