using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_ACCESO_LISTA_IDE
    {
        public T_MAE_ACCESO_LISTA_IDE()
        {
        }

        [DataMember]
        public string XID_PERMISO_LISTA_IDE { get; set; }

        [DataMember]
        public string XID_ACCESO_LISTA_IDE { get; set; }

        [DataMember]
        public string XID_INS_EMPRESA_IDE { get; set; }

        [DataMember]
        public string ID_PERMISO_LISTA_IDE { get; set; }
        

    }
}
