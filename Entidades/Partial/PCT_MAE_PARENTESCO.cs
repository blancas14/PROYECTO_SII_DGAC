using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_PARENTESCO
    {
        public T_MAE_PARENTESCO()
        { }

        [DataMember]
        public string XID_PARENTESCO { get; set; }
    }
}
