using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TRAMITE_EVALUACION
    {
        public T_MAE_TRAMITE_EVALUACION()
        {
        }

        [DataMember]
        public string XID_TRAMITE_EVALUACION { get; set; }

    }
}
