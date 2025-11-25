using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_TRABAJADOR_INFO_FINANZA
    {
        public T_GEND_TRABAJADOR_INFO_FINANZA()
        {

        }

        [DataMember]
        public string XID_TRABAJADOR_INFO_FINANZA { get; set; }
        [DataMember]
        public string XID_HTRABAJADOR { get; set; }
        [DataMember]
        public string XID_CONTRATO_TRABAJADOR { get; set; }
        [DataMember]
        public string XID_HPJ_BANCO_SUELDO { get; set; }
        [DataMember]
        public string XID_TIPO_COMISION_SEGURO { get; set; }
        [DataMember]
        public string XID_TIPO_CUENTA_BANCO_SUELDO { get; set; }
        [DataMember]
        public string XID_HPJ_BANCO_CTS { get; set; }
        [DataMember]
        public string XID_HPJ_BANCO_AFP { get; set; }
    }
}
