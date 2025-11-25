using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_CONCEPTO_PAGO_TUPA
    {
        public T_GEND_CONCEPTO_PAGO_TUPA() { }

        [DataMember]
        public string XID_CONCEPTO_PAGO_TUPA { get; set; }

        [DataMember]
        public string XID_CONCEPTO_TUPA { get; set; }

        [DataMember]
        public string XFECHA_PAGO { get; set; }

        [DataMember]
        public string XFECHA_TRAMITE { get; set; }

        [DataMember]
        public string STR_MONTO_PAGO { get; set; }
    }
}
