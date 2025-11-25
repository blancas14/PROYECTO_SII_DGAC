using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_CLASIFICACION_SUCESO
    {
        [DataMember]
        public string XID_CLASIFICACION_SUCESO { get; set; }

        [DataMember]
        public int CANTIDAD { get; set; }

        [DataMember]
        public int ACCIDENTE { get; set; }

        [DataMember]
        public int INCIDENTE_GRAVE { get; set; }

        [DataMember]
        public int INCIDENTE { get; set; }

        [DataMember]
        public string DESC_MES { get; set; }

        [DataMember]
        public int ID_MES { get; set; }
    }
}
