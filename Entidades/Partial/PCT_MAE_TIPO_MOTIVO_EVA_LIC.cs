using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_MOTIVO_EVA_LIC
    {
        public T_MAE_TIPO_MOTIVO_EVA_LIC() { }

        [DataMember]
        public string XID_TIPO_MOTIVO_EVA_LIC { get; set; }

        [DataMember]
        public string DES_FLAG_ESTADO { get; set; }
    }
}
