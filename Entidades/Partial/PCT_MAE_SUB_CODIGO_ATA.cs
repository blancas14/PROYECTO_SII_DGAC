using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_SUB_CODIGO_ATA
    {
        public T_MAE_SUB_CODIGO_ATA() { }

        [DataMember]
        public string XID_SUB_CODIGO_ATA { get; set; }

        [DataMember]
        public string XID_CODIGO_ATA { get; set; }

        
    }

}
