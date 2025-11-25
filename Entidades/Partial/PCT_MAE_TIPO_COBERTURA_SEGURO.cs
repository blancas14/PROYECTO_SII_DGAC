using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_COBERTURA_SEGURO
    {
        public T_MAE_TIPO_COBERTURA_SEGURO() { }

        [DataMember]
        public string XTIPO_COBERTURA { get; set; }
    }
}
