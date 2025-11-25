using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_REPORTE_INSPECTOR_RAI
    {
        public T_GEND_REPORTE_INSPECTOR_RAI()
        { }

        [DataMember]
        public string XID_REPORTE_INSPECTOR_RAI { get; set; }

        [DataMember]
        public string XID_RAI_AERONAVE_PA { get; set; }

        [DataMember]
        public string XID_GIRO { get; set; }

        [DataMember]
        public string DESC_GIRO { get; set; }

        [DataMember]
        public string XID_HABILITACION { get; set; }

        [DataMember]
        public string DESC_HABILITACION { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string XID_INSPECTOR { get; set; }

        [DataMember]
        public string NOM_iNSPECTOR { get; set; }

        [DataMember]
        public string XID_TIPO_INSPECTOR { get; set; }

        [DataMember]
        public string DESC_TIPO_INSPECTOR { get; set; }

        [DataMember]
        public string STR_FEC_REG { get; set; }

    }
}
