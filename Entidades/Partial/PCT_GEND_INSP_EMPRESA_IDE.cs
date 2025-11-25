using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_INSP_EMPRESA_IDE
    {
        public T_GEND_INSP_EMPRESA_IDE() { }

        [DataMember]
        public string XID_INS_EMPRESA_IDE { get; set; }

        [DataMember]
        public string XID_BANDEJA_IDE { get; set; }

        [DataMember]
        public string XID_USUARIO { get; set; }

        [DataMember]
        public string XID_INSPECTOR { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string FULLNAME_INSPECTOR { get; set; }

        [DataMember]
        public string LOGIN { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public int ID_CARGO { get; set; }

        [DataMember]
        public int ID_CARGO_IDE { get; set; }

        [DataMember]
        public string CONTRASENA { get; set; }

        [DataMember]
        public string NOMBRE_INSTRUCTOR { get; set; }

        [DataMember]
        public string CORREO_INSTRUCTOR { get; set; }

        [DataMember]
        public string NOMBRE_ARCHIVO { get; set; }

        [DataMember]
        public string PERMISOS_IDE { get; set; }
    }
}
