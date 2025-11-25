using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_CONTRATO
    {
        public T_MAE_TIPO_CONTRATO() { }

        [DataMember]
        public string XID_TIPO_CONTRATO { get; set; }
        [DataMember]
        public string  XID_CONDICION_LABORAL { get; set; }
        [DataMember]
        public string CONDICION_LABORAL { get; set; }
    }
}
