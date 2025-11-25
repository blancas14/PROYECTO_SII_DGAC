using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_ESPECIE_AVE
    {
        public T_MAE_ESPECIE_AVE() { }

        [DataMember]
        public string XID_ESPECIE_AVE { get; set; }
    }
}
