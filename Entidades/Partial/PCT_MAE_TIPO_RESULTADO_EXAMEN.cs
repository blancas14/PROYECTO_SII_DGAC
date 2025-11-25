using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_RESULTADO_EXAMEN
    {
        public T_MAE_TIPO_RESULTADO_EXAMEN() { }

        [DataMember]
        public string XID_TIPO_RESULTADO_EXAMEN { get; set; }

        [DataMember]
        public string DES_FLAG_ESTADO { get; set; }
        
    }
}
