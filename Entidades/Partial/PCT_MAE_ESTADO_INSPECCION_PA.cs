using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_ESTADO_INSPECCION_PA
    {
        public T_MAE_ESTADO_INSPECCION_PA()
        {

        }

        [DataMember]
        public string XESTADOINSPECCIONPA { get; set; }
    }
}
