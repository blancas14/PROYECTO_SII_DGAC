using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_ENFERMEDAD
    {
        public T_MAE_ENFERMEDAD()
        { }

        [DataMember]
        public string XID_ENFERMEDAD { get; set; }

        [DataMember]
        public string XID_ENFERMEDAD_FICHA { get; set; }

        [DataMember]
        public string XID_ADVERBIO { get; set; }
        
    }
}
