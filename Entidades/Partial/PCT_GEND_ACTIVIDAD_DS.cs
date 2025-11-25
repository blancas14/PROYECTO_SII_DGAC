using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ACTIVIDAD_DS
    {
        public T_GEND_ACTIVIDAD_DS()
        {
        }
        public string XID_COORDINACIONTEC_GIRO { get; set; }
        [DataMember]
        public string XCIUDAD { get; set; }
        [DataMember]
        public string XID_ACTIVIDAD_DS { get; set; }
        [DataMember]
        public string XID_TIPO_ACTIVIDAD_DS { get; set; }
        [DataMember]
        public string XID_PLAN_VIGI_ANUAL_DS { get; set; }
        [DataMember]
        public string XID_INSPECTOR { get; set; }
        [DataMember]
        public string XID_ESTADO_ACTIVIDAD { get; set; }
        [DataMember]
        public string XID_DIRECCION_COORDINACION { get; set; }
        [DataMember]
        public string XID_MES { get; set; }
        [DataMember]
        [Required]
        public string XID_ANO { get; set; }
        [DataMember]
        public string XID_TIPO_LUGAR_DS { get; set; }
        [DataMember]
        public string XID_DISTRITO { get; set; }
        [DataMember]
        [Required]
        [Display(Name = "Giro")]
        public  string XID_GIRO { get; set; }
        [DataMember]
        public string XID_LUGAR { get; set; }
        [DataMember]
        public string XID_TIPO_INSPECCION { get; set; }
        [DataMember]
        public string XID_HABILITACION { get; set; }
        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        [Display(Name = "Razón Social")]
        public string XID_PERSONA_JURIDICA_AERO { get; set; }
        [DataMember]
        public string DESC_GIRO { get; set; }
        [DataMember]
        public string DESC_HABILITACION { get; set; }
        [DataMember]
        public string DESC_TIPO_INSPECCION { get; set; }
        [DataMember]
        public string DESC_DIRECCION { get; set; }
        [DataMember]
        public string DESC_COORDINACION { get; set; }
        [DataMember]
        public string RAZON_SOCIAL { get; set; }
        [DataMember]
        public string DESC_TIPO_ACTIVIDAD { get; set; }
        [DataMember]
        public string DESC_ESTADO_ACTIVIDAD { get; set; }
        [DataMember]
        public string DESC_TIPO_LUGAR_DS { get; set; }
        [DataMember]
        public string DESC_LUGAR { get; set; }
        [DataMember]
        public string DESC_ANO { get; set; }
        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        public string XID_INSPECTOR_COLABORADOR { get; set; }

        [DataMember]
        [Display(Name = "Razon Social")]
        public List<T_GENM_PERSONA_JURIDICA> T_GENM_PERSONA_JURIDICAS { get; set; }

        [DataMember]
        public List<int> XID_INSPECTOR_OTRO { get; set; }

        [DataMember]
        public List<T_GENM_INSPECTOR> T_GENM_INSPECTORES { get; set; }

        [DataMember]
        [Display(Name = "Tipo")]
        public List<T_MAE_TIPO_ACTIVIDAD_DS> T_MAE_TIPO_ACTIVIDAD_DS { get; set; }

        [DataMember]
        [Required]
        public string XID_PLAN_VIGILANCIA_DS { get; set; }

        [DataMember]
        [Display(Name = "Fecha Inicio")]
        [Required]
        public string XFECHA_INICIO { get; set; }

        [DataMember]
        [Display(Name = "Fecha Fin")]
        [Required]
        public string XFECHA_FIN { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_INSPECCION> T_MAE_TIPO_INSPECCION { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_LUGAR_DS> T_MAE_TIPO_LUGAR_DS { get; set; }

        [DataMember]
        public List<T_MAE_AERODROMO> T_MAE_AERODROMO { get; set; }

        [DataMember]
        public List<T_GENM_HELIPUERTO> T_GENM_HELIPUERTO { get; set; }

        [DataMember]
        public List<T_GENM_DEPARTAMENTO> T_GENM_DEPARTAMENTO { get; set; }

        [DataMember]
        public List<T_GENM_PROVINCIA> T_GENM_PROVINCIA { get; set; }

        [DataMember]
        public List<T_GENM_DISTRITO> T_GENM_DISTRITO { get; set; }

        [DataMember]
        public List<T_GENM_GIRO> T_GENM_GIRO { get; set; }

        [DataMember]
        [Display(Name = "Aerodromo")]
        public int ID_AERODROMO { get; set; }

        [DataMember]
        [Display(Name = "Helipuerto")]
        public int ID_HELIPUERTO { get; set; }

        [DataMember]
        [Display(Name = "Departamento")]
        public string XDEPARTAMENTO { get; set; }

        [DataMember]
        [Display(Name = "Provincia")]
        public string XPROVINCIA { get; set; }

        [DataMember]
        [Display(Name = "Distrito")]
        public string XDISTRITO { get; set; }

        [DataMember]
        [Display(Name = "Ciudad")]
        public int ID_CIUDAD { get; set; }

        public int ID_INSPECTOR_RESPONSABLE { get; set; }

        [DataMember]
        public string NOMBRE_INSPECTOR_BASE { get; set; }

        [DataMember]
        public string NOMBRE_INSPECTORES_BASE { get; set; }

        [DataMember]
        public string XID_AERODROMO { get; set; }

        [DataMember]
        public string XID_HELIPUERTO { get; set; }

        [DataMember]
        public string XID_AERODROMO_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string RAZON_SOCIAL_COMPLETA { get; set; }

        [DataMember]
        public string AERODROMO_DESCRIPCION_COMPLETA { get; set; }

        [DataMember]
        public string DESC_CIUDAD { get; set; }

        [DataMember]
        public List<int> XID_INSPECCIONES { get; set; }

        [DataMember]
        public string RAZON_SOCIAL_AVSEC { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public string XID_CIUDAD { get; set; }

        [DataMember]
        public int FLG_COORDINACION_TECNICA { get; set; }
        
        [DataMember]
        public string XDES_RAZON_SOCIAL { get; set; }

        [DataMember]
        public string XID_GIROS { get; set; }
        [DataMember]
        public string XGIROS { get; set; }
        [DataMember]
        public string DESC_MES { get; set; }
        [DataMember]
        public string XID_HABILITACIONES { get; set; }

        [DataMember]
        public int FLG_REPROGRAMADO { get; set; }

        [DataMember]
        public int ID_CARGO { get; set; }

        [DataMember]
        [Display(Name = "Inspector:")]
        public string NOMBRE_INSPECTOR { get; set; }

        [DataMember]
        public List<string> XID_PERSONA_JURIDICA_AVS { get; set; }

        public string X_FECHA_INICIO { get; set; }

        public string X_FECHA_FIN { get; set; }

        [DataMember]
        public string DES_ESTADO_ACTIVIDAD_X { get; set; }

        [DataMember]
        public string DESC_ESTADO_REPROGRMACION { get; set; }

        [DataMember]
        public string XID_LISTA_VERIFICACION_DSA { get; set; }

        [DataMember]
        public string NRO_CERTIFICADO { get; set; }

        [DataMember]
        public string ABREVIATURA_GIRO { get; set; }

        [DataMember]
        public string FLG_HABILITADO { get; set; }

        [DataMember]
        public int ID_INSPECCION_BASE { get; set; }

        [DataMember]
        public bool FLG_ACCESO { get; set; }

        [DataMember]
        public string DESC_AERODROMO { get; set; }

        [DataMember]
        public string DESC_HELIPUERTO { get; set; }

        [DataMember]
        public string OACI_AERODROMO { get; set; }

        [DataMember]
        public string OACI_HELIPUERTO { get; set; }

        [DataMember]
        public int URL_VALIDACION { get; set; }

        [DataMember]
        public int FLG_LISTA_SMS { get; set; }


    }
}
