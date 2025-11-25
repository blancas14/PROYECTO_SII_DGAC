using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_HABILITACION_LIC
    {
        [DataMember]
        public string XID_HABILITACION_LIC { get; set; }

        [DataMember]
        public string XID_TIPO_HABILITACION_LIC { get; set; }

        [DataMember]
        public string XID_LICENCIA { get; set; }

        [DataMember]
        public string XFECHA_EXPEDICION { get; set; }
     
        [DataMember]
        public string TIPO_HABILITACION { get; set; }

        [DataMember]
        public string TIPO_LICENCIA { get; set; }

        [DataMember]
        public string XFLG_SUSPENCION { get; set; }

        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }


        [DataMember]
        public string MOTIVO_SUSPENCION { get; set; }

        [DataMember]
        public string XFECHA_SUSPENCION { get; set; }
        
        [DataMember]
        public string XFECHA_VENCIMIENTO { get; set; }
    }
}
