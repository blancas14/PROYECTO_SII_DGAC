using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_ESTADO_PLANVIGILANCIA_DS
    {
        public T_MAE_ESTADO_PLANVIGILANCIA_DS()
        { }

        [DataMember]
        public string XESTADO_PLANVIGILANCIA_DS { get; set; }

    }
}
