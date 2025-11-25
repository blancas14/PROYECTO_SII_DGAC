using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_CATEGORIA_CAPACITACION
    {
        public T_MAE_CATEGORIA_CAPACITACION() { }

        [DataMember]
        public string XID_CATEGORIA_CAPACITACION { get; set; }
    }
}
