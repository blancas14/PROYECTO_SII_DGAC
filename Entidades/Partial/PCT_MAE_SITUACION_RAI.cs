using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_SITUACION_RAI
    {
        public T_MAE_SITUACION_RAI() { }

        [DataMember]
        public string XID_SITUACION_RAI { get; set; }
    }
}
