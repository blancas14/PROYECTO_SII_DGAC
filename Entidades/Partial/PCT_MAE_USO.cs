using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_USO
    {
        public T_MAE_USO() { }

        [DataMember]
        public string XID_USO { get; set; }
    }
}
