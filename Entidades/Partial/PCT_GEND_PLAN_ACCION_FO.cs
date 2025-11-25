using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_PLAN_ACCION_FO
    {
        public T_GEND_PLAN_ACCION_FO() { }

        [DataMember]
        public string XID_DET_PLAN_ACCION { get; set; }

        [DataMember]
        public string XID_PLAN_ACCION_FO { get; set; }

        [DataMember]
        public int IDENTIFICADOR { get; set; }


    }
}
