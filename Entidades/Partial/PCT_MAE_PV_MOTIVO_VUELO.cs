using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_PV_MOTIVO_VUELO
    {
        public T_MAE_PV_MOTIVO_VUELO() { }

        [DataMember]
        public string XID_PV_MOTIVO_VUELO { get; set; }
        [DataMember]
        public string ESTADO { get; set; }
    }
}
