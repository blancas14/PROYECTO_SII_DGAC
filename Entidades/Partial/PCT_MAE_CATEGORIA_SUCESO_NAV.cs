using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_CATEGORIA_SUCESO_NAV
    {
        public T_MAE_CATEGORIA_SUCESO_NAV() { }

        [DataMember]
        public string XID_CATEGORIA_SUCESO_NAV { get; set; }
    }
}
