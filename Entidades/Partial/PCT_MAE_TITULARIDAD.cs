using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TITULARIDAD
    {
        public T_MAE_TITULARIDAD(){}

        [DataMember]
        public string XID_TITULARIDAD { get; set; }
    }
}
