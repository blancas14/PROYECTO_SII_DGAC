using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_TIPO_CUENTA
    {
        public T_GENM_TIPO_CUENTA() { }

        [DataMember]
        public string XID_TIPO_CUENTA { get; set; }
    }
}
