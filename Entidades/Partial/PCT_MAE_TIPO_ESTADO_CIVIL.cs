using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_ESTADO_CIVIL
    {
        public T_MAE_TIPO_ESTADO_CIVIL()
        {
        }

        [DataMember]
        public string XTIPOESTADOCIVIL { get; set; }

        //PARA LOS CONTACTOS
        [DataMember]
        public string XID_CESTADOCIVIL { get; set; }
    }
}
