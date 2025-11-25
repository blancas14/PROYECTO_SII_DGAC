using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TAXONOMIA_SUCESO
    {
        [DataMember]
        public string XID_TAXONOMIA_SUCESO { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }
    }
}
