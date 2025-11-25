using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_ESFERA_INSTRUCCION
    {
        public T_MAE_ESFERA_INSTRUCCION() { }

        [DataMember]
        public string XID_ESFERA_INSTRUCCION { get; set; }

        [DataMember]
        public string FLG_RESULT { get; set; }

    }
}
