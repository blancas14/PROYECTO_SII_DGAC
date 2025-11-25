using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_INSTITUCION
    {
        public T_MAE_INSTITUCION() { }

        [DataMember]
        public string XID_INSTITUCION { get; set; }
    }
}
