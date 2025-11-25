using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_FORMATO_PER
    {
        public T_MAE_FORMATO_PER() { }

        [DataMember]
        public string XID_FORMATO_PER { get; set; }

        [DataMember]
        public int ID_CALIFICACION_PER { get; set; }

        


    }
}
