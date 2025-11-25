using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_EST_ACTIVIDAD_OACI
    {
        public T_MAE_EST_ACTIVIDAD_OACI() { }

        [DataMember]
        public string XID_EST_ACTIVIDAD_OACI { get; set; }
    }
}
