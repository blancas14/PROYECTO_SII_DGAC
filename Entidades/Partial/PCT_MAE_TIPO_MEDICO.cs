using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_MEDICO
    {
        public T_MAE_TIPO_MEDICO() { }

        [DataMember]
        public string XID_TIPO_MEDICO { get; set; }
    }
}
