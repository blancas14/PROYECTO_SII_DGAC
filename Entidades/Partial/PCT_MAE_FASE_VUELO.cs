using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_FASE_VUELO
    {
        public T_MAE_FASE_VUELO() { }

        [DataMember]
        public string XID_FASE_VUELO { get; set; }

        [DataMember]
        public string XID_FASE_SUCESO { get; set; }

        [DataMember]
        public string DESC_FASE_SUCESO { get; set; }

        [DataMember]
        public int CANTIDAD { get; set; }
    }
}
