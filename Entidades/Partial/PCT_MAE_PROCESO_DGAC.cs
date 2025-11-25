using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_PROCESO_DGAC
    {
        public T_MAE_PROCESO_DGAC()
        {
        }

        [DataMember]
        public string XID_PROCESO_DGAC { get; set; }
    }
}
