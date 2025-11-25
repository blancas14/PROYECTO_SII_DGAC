using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_DATOS_NAV_NO
    {
        public T_GENM_DATOS_NAV_NO() { }

        [DataMember]
        public string XID_DATOS_NAV_NO { get; set; }

        [DataMember]
        public string XID_SUCESO_NO { get; set; }

        [DataMember]
        public string XID_CATEGORIA_SUCESO_NAV { get; set; }  

        [DataMember]
        public string XID_CONDICION_METEROLOGICA { get; set; }

        [DataMember]        
        public string XID_CLASE_SUCESO { get; set; }

        [DataMember]        
        public string XID_ESPACIO_SUCESO { get; set; }

        [DataMember]        
        public string XID_SERVICIO_ATS { get; set; }

        [DataMember]        
        public string XID_SERVICIO_ATC { get; set; }

        [DataMember]        
        public string XID_FASE_VUELO_NAV { get; set; }

        [DataMember]
        public string XID_CONFLICTO { get; set; }

        [DataMember]
        public string XID_TIPO_CONFLICTO { get; set; }

        [DataMember]
        public string XID_EQUIPO_VIGILANCIA { get; set; }

        [DataMember]        
        public string XID_DEPENDENCIA_ATS { get; set; }
    }
}
