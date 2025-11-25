using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_INSPECCION_BASE_DETALLE
    {
        public T_GEND_INSPECCION_BASE_DETALLE()
        {        
        }

        [DataMember]
        public string XID_INSPECCION_BASE_DETALLE { get; set; }

        [DataMember]
        public string XID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public string XID_PLAN_VIGI_ANUAL_DS { get; set; }

        [DataMember]
        public string XID_ACTIVIDAD { get; set; }

        [DataMember]
        public string XID_INSPECCION { get; set; }

        [DataMember]
        public string XID_INSPECCION_BASE { get; set; }

        [DataMember]
        public string CORDINACION_TECNICA { get; set; } 

        [DataMember]
        public string PLAN_ANUAL { get; set; }

        [DataMember]
        public string PLAN_MENSUAL { get; set; }
            
        [DataMember]
        public string INSPECCION { get; set; }

    }
}
