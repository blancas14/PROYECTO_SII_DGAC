using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_MAE_ESTADO_ACTIVIDAD_DS
    {
        public T_MAE_ESTADO_ACTIVIDAD_DS(){}

        [DataMember]
        public string XESTADO_ACTIVIDAD_DS {get; set;}

    }
}
