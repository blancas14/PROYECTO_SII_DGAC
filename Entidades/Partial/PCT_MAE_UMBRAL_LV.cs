using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_UMBRAL_LV
    {
        public T_MAE_UMBRAL_LV()
        {
        }

        [DataMember]
        public string XID_LISTA_VERIFICACION_DSA { get; set; }
    }
}
