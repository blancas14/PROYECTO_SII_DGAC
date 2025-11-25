using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;


namespace Entidades
{
    public partial class T_GEND_REPORTE_RAI_AERONAVE_PA
    {
        public T_GEND_REPORTE_RAI_AERONAVE_PA()
        { }

        [DataMember]
        public string XID_RAI_AERONAVE_PA { get; set; }

        [DataMember]
        public string XID_REPORTE_RAI { get; set; }

        [DataMember]
        public string XID_AERONAVE_PA { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_AREA_RESTRICTIVA_RAI { get; set; }

        [DataMember]
        public string XID_FASE_VUELO_RAI { get; set; }

        [DataMember]
        public string XID_PRECATEGORIZACION_RAI { get; set; }

        [DataMember]
        public string XID_TIPO_OCURRENCIA_RAI { get; set; }

        [DataMember]
        public string XCONTREGISTRO { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public int RNUM { get; set; }

        [DataMember]
        public string XID_NOTIFICACION { get; set; }

        [DataMember]
        public string STR_FECHA_NOTIFICACION { get; set; }

        [DataMember]
        public string FLG_RECEPCIONADO { get; set; }


    }
}
