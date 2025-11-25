using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_CATEGORIA_ADRED
    {
        public T_MAE_CATEGORIA_ADRED() { }

        [DataMember]
        public string XID_CATEGORIA_ADRED { get; set; }
    }
}
