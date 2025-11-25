using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PLAN_ANUAL_PS
    {
        public T_GENM_PLAN_ANUAL_PS() { }
        
        [DataMember]
        public string XID_PLAN_ANUAL_PS { get; set; }

        [DataMember]
        public string XID_PLAN_PRUEBA_SEGURIDAD { get; set; }

        [DataMember]
        public string XID_ANO { get; set; }

        [DataMember]
        public string XID_MES { get; set; }

        [DataMember]
        public string XID_GIRO { get; set; }

        [DataMember]
        public string XID_HABILITACION { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public string XID_CIUDAD { get; set; }

        [DataMember]
        public string XID_TIPO_PRUEBA_SEGURIDAD { get; set; }

        [DataMember]
        public string XID_ESTADO_PRUEBA_SEGURIDAD { get; set; }

        [DataMember]
        public string XID_PLAN_ANUAL_REPROGRAMADO { get; set; }

        [DataMember]
        public string DESCRIPCION_ANO { get; set; }
        
        [DataMember]
        public List<T_GENM_CIUDAD> l_T_Genm_Ciudad { get; set; }

        [DataMember]
        public List<string> l_Idx_Empresa { get; set; }

        [DataMember]
        public int ASIGNADO { get; set; }

        [DataMember]
        public List<T_MAE_MES> l_T_Mae_Mes { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_PRUEBA_SEGURIDAD> l_T_Mae_Tipo_Prueba_Seguridad { get; set; }

        [DataMember]
        public List<T_MAE_ESTADO_PRUEBA_SEGURIDAD> l_T_Mae_Estado_Prueba { get; set; }

        [DataMember]
        public List<T_GENM_INSPECTOR> l_T_Genm_Inspector { get; set; }

        [DataMember]
        public List<string> l_Idx_Tipo_Prueba { get; set; }

        [DataMember]
        [Display(Name = "Cantidad")]
        public int CANT_INSPECCION { get; set; }

        [DataMember]
        [Display(Name = "Inspector")]
        public string NOMBRE_INSPECTOR { get; set; }

        [DataMember]
        public string DESCRIPCION_MES { get; set; }

        [DataMember]
        public string DESCRIPCION_PRUEBA { get; set; }

        [DataMember]
        public string DESCRIPCION_ESTADO { get; set; }

        [DataMember]
        public string DESCRIPCION_PLAN_PRUEBA { get; set; }

        [DataMember]
        [Display(Name = "Empresa")]
        public string DESC_EMPRESA { get; set; }

        [DataMember]
        [Display(Name = "Giro")]
        public string DESC_GIRO { get; set; }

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
        public string NOMBRE_INSPECTOR_PLANIFICA { get; set; }

        [DataMember]
        public string NOMBRE_INSPECTOR_EJECUTA { get; set; }
                
        
    }
}
