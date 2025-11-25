using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades 
{
    public partial class T_MAE_FASE_CERTIFICACION
    {
        public T_MAE_FASE_CERTIFICACION() { }

        [DataMember]
        public string XID_FASE_CERTIFICACION { get; set; }

        [DataMember]
        public string DESCRIPCION_CORTA { get; set; }
    }
}
