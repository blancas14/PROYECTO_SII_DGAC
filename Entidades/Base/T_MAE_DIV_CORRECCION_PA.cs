using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_MAE_DIV_CORRECCION_PA
    {
        [DataMember]
        public int ID_DIV_CORRECCION_PA { get; set; }

        [DataMember]
        public string DIV { get; set; }
    }
}
