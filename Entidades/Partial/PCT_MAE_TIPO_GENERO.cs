using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_GENERO
    {
        public T_MAE_TIPO_GENERO()
        {
        }

        [DataMember]
        public string XTIPOGENERO { get; set; }

        //PARA LOS CONTACTOS
        [DataMember]
        public string XID_CGENERO { get; set; }
    }
}
