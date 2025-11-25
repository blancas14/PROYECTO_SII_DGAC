using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_INSPECCION_PS
    {
        public T_GENM_INSPECCION_PS() { }

        [DataMember]
        public string XID_INSPECCION_PS { get; set; }

        [DataMember]
        public string XID_PLAN_ANUAL_PS { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_PLAN_PRUEBA_SEGURIDAD { get; set; }

        [DataMember]
        [Display(Name = "Empresa")]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        [Display(Name = "Inspector")]
        public string NOMBRE_INSPECTOR { get; set; }

        [DataMember]
        public string NOMBRE_EJECUTOR { get; set; }

        [DataMember]
        public string DESC_ANIO { get; set; }

        [DataMember]
        [Display(Name = "Giro")]
        public string DESC_GIRO { get; set; }

        [DataMember]
        [Display(Name = "Giro")]
        public string DESC_MES { get; set; }

        [DataMember]
        [Display(Name = "Habilitacion")]
        public string DESC_HABILITACION { get; set; }

        [DataMember]
        [Display(Name = "Tipo Prueba")]
        public string DESC_TIPO_PRUEBA { get; set; }

        [DataMember]
        [Display(Name = "Ciudad")]
        public string DESC_CIUDAD { get; set; }

        [DataMember]
        public bool FLG_INSPECCION_PS { get; set; }

        [DataMember]
        public string DIA_FECHA { get; set; }

        [DataMember]
        public string HORA_PRUEBA { get; set; }

        [DataMember]
        public string DIRECCION { get; set; }

        [DataMember]
        public int ORDEN { get; set; }

        [DataMember]
        public string XFECHA_PRUEBA { get; set; }

        [DataMember]
        public string XFECHA_OFICIO { get; set; }

        [DataMember]
        public string RESPUESTA { get; set; }
                
    }
}
