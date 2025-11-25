using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_RESULTADO
    {
        public T_MAE_TIPO_RESULTADO()
        {}

        [DataMember]
        public string XID_TIPO_RESULTADO {get; set;}
    }
}
