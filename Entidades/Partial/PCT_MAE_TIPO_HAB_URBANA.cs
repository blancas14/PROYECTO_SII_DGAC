using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades 
{
    public partial class T_MAE_TIPO_HAB_URBANA
    {
        public T_MAE_TIPO_HAB_URBANA()
        {
        }

        [DataMember]
        public string XTIPOHABURBANA { get; set; }
    }
}
