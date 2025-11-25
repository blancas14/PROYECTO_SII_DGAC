using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_AREA_RESTRICTIVA_RAI
    {
        public T_MAE_AREA_RESTRICTIVA_RAI() { }

        [DataMember]
        public string XID_AREA_RESTRICTIVA_RAI { get; set; }

        [DataMember]
        public string DESCRIPCION_ESTADO { get; set; }

        [DataMember]
        public string XID_AREA_CT { get; set; }

    }
}
