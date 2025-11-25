using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_PARQUE_AEREO
    {
        public T_MAE_TIPO_PARQUE_AEREO()
        { }

        [DataMember]
        public string XID_TIPO_PARQUE_AEREO { get; set; }

    }
}
