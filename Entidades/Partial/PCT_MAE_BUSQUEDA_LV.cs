using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_BUSQUEDA_LV
    {
        public T_MAE_BUSQUEDA_LV()
        {
        }

        [DataMember]
        public string XID_LISTA_VERIFICACION_DSA { get; set; }
        
    }
}
