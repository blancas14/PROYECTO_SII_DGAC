using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_WWSS_SERVICE
    {
        public T_MAE_WWSS_SERVICE() { }

        [DataMember]
        public string XID_WWSS_SERVICE { get; set; }
    }
}
