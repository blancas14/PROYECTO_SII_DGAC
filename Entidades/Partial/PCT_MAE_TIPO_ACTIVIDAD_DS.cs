using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_ACTIVIDAD_DS
    {
        public T_MAE_TIPO_ACTIVIDAD_DS()
        { }

        [DataMember]
        public string XTIPO_ACTIVIDAD_DS { get; set; }
    }
}
