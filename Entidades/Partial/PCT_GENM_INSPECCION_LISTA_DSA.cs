using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_INSPECCION_LISTA_DSA
    {
        public T_GENM_INSPECCION_LISTA_DSA() { }

        [DataMember]
        public string XID_INSPECCION_LISTA_DSA { get; set; }

        [DataMember]
        public string XID_LISTA_VERIFICACION_DSA { get; set; }

        [DataMember]
        public string XID_TIPO_LUGAR { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_GIRO { get; set; }

        [DataMember]
        public string XID_HABILITACION { get; set; }

        [DataMember]
        public string XID_TIPO_INSPECCION { get; set; }

        [DataMember]
        public string XID_AERODROMO { get; set; }

        [DataMember]
        public string XID_HELIPUERTO { get; set; }

        [DataMember]
        public string XID_CIUDAD { get; set; }

        [DataMember]
        public string XID_TIPO_ACTIVIDAD_DS { get; set; }

        [DataMember]
        public string XID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public string XID_DIRECCION_COORDINACION { get; set; }

        [DataMember]
        public string XID_PLAN_VIGILANCIA_DS { get; set; }

        [DataMember]
        public string XID_PLAN_VIGI_ANUAL_DS { get; set; }

        [DataMember]
        public string XID_ACTIVIDAD_DS { get; set; }
         
        [DataMember]
        public string XID_LISTA_ASOCIADA_DSA { get; set; }

        [DataMember]
        public string XID_INSPECCION { get; set; }

        [DataMember]
        public string XID_PAIS { get; set; }

        [DataMember]
        public string XID_LUGAR_CIUDAD { get; set; }

        [DataMember]
        public string XID_INSPECTOR { get; set; }

        [DataMember]
        public string XID_TIPO_APROBACION { get; set; }

        [DataMember]
        public string XID_TIPO_CALIFICACION { get; set; }
        
        [DataMember]
        [Display(Name = "Lugar Inicio")]
        public int ID_AERODROMO_INICIO { get; set; }

        [DataMember]
        [Display(Name = "Lugar Fin")]
        public int ID_AERODROMO_FIN { get; set; }

        [DataMember]
        [Display(Name = "Lugar Inicio")]
        public int ID_HELIPUERTO_INICIO { get; set; }

        [DataMember]
        [Display(Name = "Lugar Fin")]
        public int ID_HELIPUERTO_FIN { get; set; }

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
        public bool FLG_INSPECCION_LISTA { get; set; }

        public List<int> ID_DET_ITEM_CONTENIDO_DSA { get; set; }

        [DataMember]
        public bool FLG_HAB_DISCREPANCIA { get; set; }

        [DataMember]
        public bool FLG_FIRMA_LISTA { get; set; }

        [DataMember]
        public string FLG_INSERTAR { get; set; }

        [DataMember]
        public string DESC_TIPO_INSPECCION { get; set; }
        
        [DataMember]
        public List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_GENM_PLAN_VIGI_ANUAL_DS { get; set; }

        [DataMember]
        public List<T_MAE_MES> l_T_MAE_MES { get; set; }

        [DataMember]
        public List<T_GEND_ACTIVIDAD_DS> l_T_GEND_ACTIVIDAD_DS { get; set; }

        [DataMember]
        public List<T_MAE_MES> l_T_MAE_MES_PROGRAMADA { get; set; }

        [DataMember]
        public bool LV_VALIDA { get; set; }

        [DataMember]
        public string UMBRAL_01 { get; set; }

        [DataMember]
        public string UMBRAL_02 { get; set; }

        [DataMember]
        public string UMBRAL_03 { get; set; }

        [DataMember]
        public string UMBRAL_04 { get; set; }

    }
}
