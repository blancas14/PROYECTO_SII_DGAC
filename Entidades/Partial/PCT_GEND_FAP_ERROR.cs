using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    
    public partial class T_GEND_FAP_ERROR
    {
        public T_GEND_FAP_ERROR() { }

        [DataMember]
        public string XID_FAP_ERROR { get; set; }

        [DataMember]
        public string XID_FAP { get; set; }

        [DataMember]
        public string XNOMBRE_FAP { get; set; }
        
    }
}
