using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_RESTRICCION_MEDICA
    {
        public T_MAE_RESTRICCION_MEDICA()
        {
        }

        [DataMember]
        public string XID_RESTRICCION_MEDICA { get; set; }

        [DataMember]
        public string DES_FLAG_ESTADO { get; set; }



    }
}
