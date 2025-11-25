using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_VIA
    {
        public T_MAE_TIPO_VIA()
        {
        }

        [DataMember]
        public string XTIPOVIA { get; set; }
    }
}
