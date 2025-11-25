using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PLAN_ANUAL_MEDICO
    {
        public T_GENM_PLAN_ANUAL_MEDICO() { }

        [DataMember]
        public string XID_PLAN_ANUAL_MEDICO { get; set; }

        [DataMember]
        public string XID_PLAN_MEDICO { get; set; }

        [DataMember]
        public string XID_ANO { get; set; }

        [DataMember]
        public string XID_AERODROMO { get; set; }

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
        public string XID_TIPO_INSPECCION_MEDICO { get; set; }

        [DataMember]
        public string XID_EST_PLAN_ANUAL_MEDICO { get; set; }

        [DataMember]
        public string XID_PLAN_ANUAL_REPROGRAMADO { get; set; }

        [DataMember]
        public string DESCRIPCION_ANO { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_NATURAL> l_T_Genm_Persona_Natural { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica { get; set; }

        [DataMember]
        public int ASIGNADO { get; set; }

        [DataMember]
        public List<T_MAE_MES> l_T_Mae_Mes { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_INSPECCION_MEDICO> l_T_Mae_Tipo_Inspeccion_Medico { get; set; }

        [DataMember]
        public List<T_MAE_EST_PLAN_ANUAL_MEDICO> l_T_Mae_Estado_Plan_Anual_Medico { get; set; }
        
        [DataMember]
        [Display(Name = "Cantidad")]
        public int CANT_INSPECCION { get; set; }

        [DataMember]
        [Display(Name = "Persona")]
        public string NOMBRE_PERSONA { get; set; }

        [DataMember]
        public string DESCRIPCION_MES { get; set; }
                
        [DataMember]
        public string DESCRIPCION_ESTADO { get; set; }

        [DataMember]
        public string ESTADO_INSPECCION { get; set; }

        [DataMember]
        public string DESCRIPCION_INSPECCION { get; set; }

        [DataMember]
        public string LOGIN { get; set; }

        [DataMember]
        public string DESCRIPCION_PLAN_PRUEBA { get; set; }

        [DataMember]
        [Display(Name = "Empresa")]
        public string DESC_EMPRESA { get; set; }

        [DataMember]
        [Display(Name = "Aeródromo")]
        public string DESC_AERODROMO { get; set; }

        [DataMember]
        [Display(Name = "Giro")]
        public string DESC_GIRO { get; set; }

        [DataMember]
        [Display(Name = "Habilitacion")]
        public string DESC_HABILITACION { get; set; }

        [DataMember]
        [Display(Name = "Tipo Prueba")]
        public string DESC_TIPO_INSPECCION_MEDICO { get; set; }
        
        [DataMember]
        public string NOMBRE_PERSONA_PLANIFICA { get; set; }

        [DataMember]
        public string NOMBRE_PERSONA_EJECUTA { get; set; }

        [DataMember]
        [Display(Name = "Médico")]
        public string NOMBRE_MEDICO { get; set; }

        [DataMember]
        public bool FLG_COORDINADOR { get; set; }

        [DataMember]
        public List<string> ID_EMPRESAS { get; set; }

        [DataMember]
        public List<string> ID_GIROS { get; set; }

        [DataMember]
        public List<string> ID_AERODROMOS { get; set; }
        

    }
}
