using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_RESULTADO_LISTA_DSA
    {
        public T_MAE_RESULTADO_LISTA_DSA() { }

        [DataMember]
        public string XID_RESULTADO_LISTA_DSA { get; set; }
    }
}
