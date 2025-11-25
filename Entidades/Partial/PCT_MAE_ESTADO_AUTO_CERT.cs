using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_ESTADO_AUTO_CERT
    {
        public T_MAE_ESTADO_AUTO_CERT() { }

        [DataMember]
        public string XESTADO_AUTO_CERT { get; set; }
    }
}
