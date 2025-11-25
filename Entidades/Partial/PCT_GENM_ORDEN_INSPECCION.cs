using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GENM_ORDEN_INSPECCION
    {
        public T_GENM_ORDEN_INSPECCION()
        {

        }

        [DataMember]
        public string XID_ORDEN_INSPECCION { get; set; }

        [DataMember]
        public string XID_CORRELATIVO { get; set; } 

        [DataMember]
        [Display(Name = "Tipo Actividad")]
        public string XID_TIPO_ACTIVIDAD { get; set; }
        [DataMember]
        [Display(Name = "Inspector")]
        public string XID_INSPECTOR { get; set; }

        [DataMember]
        [Display(Name = "")]
        public string XID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        [Display(Name = "Coordinador Técnico")]
        public string XID_COORDINADOR_TECNICO { get; set; }

        [DataMember]
        [Display(Name = "Director")]
        public string XID_DIRECTOR { get; set; }

        [DataMember]
        [Display(Name = "Dirección")]
        public string XID_DIRECCION { get; set; } 

        [DataMember]
        [Display(Name = "Compañía")]
        public string XID_COMPANIA { get; set; }     
        [DataMember]
        [Display(Name = "Moneda")]
        public string XID_MONEDA { get; set; }
        [DataMember]
        [Display(Name = "Viatico")]
        public string XID_VIATICO { get; set; }
        [DataMember]
        [Display(Name = "Pasaje Terrestre")]
        public string XID_PSJTERRESTRE { get; set; }
        [DataMember]
        [Display(Name = "Pasaje Aereo")]
        public string XID_PSJAEREO { get; set; }
        [DataMember]
        [Display(Name = "Movilidad")]
        public string XID_MOVILIDAD { get; set; }
        [DataMember]
        [Display(Name = "Estado")]
        public string XID_ESTADO { get; set; } 
        [DataMember]
        
        [Display(Name = "Tipo Inspección")]
        public string XID_TIPOINSPECCION { get; set; }
    }
}
