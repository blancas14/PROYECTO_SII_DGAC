using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_TITULO_SUCESO_NO
    {
        public T_GEND_TITULO_SUCESO_NO() { }

        [DataMember]
        public string XID_DET_TITULO_SUCESO_NO { get; set; }

        [DataMember]
        public string XID_SUCESO_NO { get; set; }
    }
}
