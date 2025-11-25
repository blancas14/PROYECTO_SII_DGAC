using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_REGISTRO_SINOV
    {
        public T_GEND_REGISTRO_SINOV()
        {
        }

        [DataMember]
        public string XID_SINOV_DGAC { get; set; }

        [DataMember]
        public string LOGIN_I { get; set; }

        [DataMember]
        public int ID_USUARIO_F { get; set; }

        [DataMember]
        public int ID_USUARIO_INSPECTOR { get; set; }

        [DataMember]
        public string ID_TAXONOMIA_SUCESO_l { get; set; }

        [DataMember]
        public int ID_TAXONOMIA_SUCESO { get; set; }

        [DataMember]
        public string OBS_ADICIONAL { get; set; }

        [DataMember]
        public string CORREO_DESTINATARIO { get; set; }

        [DataMember]
        public int ID_PERFIL { get; set; }
    }
}
