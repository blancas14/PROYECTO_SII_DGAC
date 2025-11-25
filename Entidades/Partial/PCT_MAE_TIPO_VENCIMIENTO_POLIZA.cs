using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_VENCIMIENTO_POLIZA
    {
        public T_MAE_TIPO_VENCIMIENTO_POLIZA() { }

        [DataMember]
        public string XTIPO_VENCIMIENTO_POLIZA { get; set; }
    }
}
