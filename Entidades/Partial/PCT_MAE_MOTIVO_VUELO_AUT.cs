using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_MOTIVO_VUELO_AUT
    {
        public T_MAE_MOTIVO_VUELO_AUT() { }

        [DataMember]
        public string XID_MOTIVO_VUELO_AUT { get; set; }
        [DataMember]
        public string XID_PERMISO_AMBITO { get; set; }
        [DataMember]
        public string DESC_AUTORIZACION { get; set; }
        [DataMember]
        public string XID_TIPO_AMBITO { get; set; }
        [DataMember]
        public string XID_TIPO_AUTORIZACION { get; set; }
    }
}
