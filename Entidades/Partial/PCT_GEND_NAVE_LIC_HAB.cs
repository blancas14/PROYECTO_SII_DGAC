using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_NAVE_LIC_HAB
    {
        public T_GEND_NAVE_LIC_HAB()
        {
        }

        [DataMember]
        public string XID_NAVE_LIC_HAB { get; set; }

        [DataMember]
        public string XID_TIPO_AERONAVE_MODELO { get; set; }

        [DataMember]
        public string XID_TIPO_TRIPULACION { get; set; }

        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string XID_TIPO_HABILITACION_LIC { get; set; }

        [DataMember]
        public string DES_AERONAVE { get; set; }

        [DataMember]
        public string DES_TIPO_TRIPULACION { get; set; }

        [DataMember]
        public string DES_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string DES_TIPO_HABILITACION { get; set; }

    }
}
