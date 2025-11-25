using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_EQUIPAMENTO_RPAS
    {
        public T_MAE_EQUIPAMENTO_RPAS() { }

        [DataMember]
        public string XID_EQUIPAMENTO_RPAS { get; set; }
    }
}
