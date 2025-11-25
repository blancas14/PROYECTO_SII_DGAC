using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_LUGAR_TRAMO
    {
        public T_MAE_LUGAR_TRAMO() { }

        [DataMember]
        public string XLUGARTRAMO { get; set; }

        [DataMember]
        public string DESCRIPCION_ESTADO { get; set; }

    }
}
