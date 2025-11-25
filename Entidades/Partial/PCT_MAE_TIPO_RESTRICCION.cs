using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_RESTRICCION
    {
        public T_MAE_TIPO_RESTRICCION() { }

        [DataMember]
        public string XID_TIPO_RESTRICCION { get; set; }
    }
}
