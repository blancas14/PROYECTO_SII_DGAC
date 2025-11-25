using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_INSPECCION
    {
        public T_GENM_INSPECCION() { }

        [DataMember]
        public string XINSPECCION { get; set; }
        [DataMember]
        public string XACTIVIDAD_DS { get; set; }
        [DataMember]
        public string XTIPO_ACTIVIDAD_DS { get; set; }
        [DataMember]
        [Display(Name = "Empresa:")]
        public string XPERSONA_JURIDICA { get; set; }
        [DataMember]
        public string XDIRECCION_COORDINACION { get; set; }
        [DataMember]
        public string XFECHA_INICIO { get; set; }
        [DataMember]
        public string XFECHA_FIN { get; set; }
        [DataMember]
        public string XFECHA_INSPECCION { get; set; }
        [DataMember]
        [Display(Name = "Lugar Inicio:")]
        public string XLUGAR_INICIO { get; set; }
        [DataMember]
        [Display(Name = "Lugar Fin:")]
        public string XLUGAR_FIN { get; set; }
        [DataMember]
        [Display(Name = "Giro:")]
        public string XGIRO { get; set; }
        [DataMember]
        [Display(Name = "Tipo Inspección:")]
        public string XTIPO_INSPECCION { get; set; }
        [DataMember]
        public string XHABILITACION { get; set; }
        [DataMember]
        public T_GEND_ACTIVIDAD_DS CT_GENM_ACTIVIDAD_DS { get; set; }
        [DataMember]
        public T_GENM_DEPARTAMENTO CT_GENM_DEPARTAMENTO { get; set; }
        [DataMember]
        public T_GENM_PROVINCIA CT_GENM_PROVINCIA { get; set; }
        [DataMember]
        public T_GENM_DISTRITO CT_GENM_DISTRITO { get; set; }
        [DataMember]
        public T_GENM_PAIS CT_GENM_PAIS { get; set; }
        [DataMember]
        public T_MAE_TIPO_LUGAR_DS CT_MAE_TIPO_LUEGAR_DS { get; set; }
        [DataMember]
        public T_GENM_CIUDAD CT_GENM_CIUDAD { get; set; }
        [DataMember]
        public T_MAE_AERODROMO CT_MAE_AERODROMO { get; set; }
        [DataMember]
        public T_GENM_HELIPUERTO CT_GENM_HELIPUERTO { get; set; }
        [DataMember]
        public  string  XAERODROMO  { get; set; }
        [DataMember]
        [Display(Name = "Departamento:")]
        public string XDEPARTAMENTO { get; set; }
        [DataMember]
        [Display(Name = "Provincia:")]
        public string XPROVINCIA { get; set; }
        [DataMember]
        [Display(Name = "Distrito:")]
        public string XDISTRITO { get; set; }
        [DataMember]
        [Display(Name = "País:")]
        public string XPAIS { get; set; }
        [DataMember]
        [Display(Name = "Ciudad:")]
        public string XCIUDAD { get; set; }
        [DataMember]
        [Display(Name = "MatrÍcula:")]
        public string XMATRICULA { get; set; }
        [DataMember]
        public string XTIPO_LUGAR { get; set; }
        [DataMember]
        public string XID_PLAN_VIGILANCIA_DS { get; set; }
        [DataMember]
        public string XID_OFICIO_INSP { get; set; }
        [DataMember]
        public string XID_OFICIO_REITERATIVO { get; set; }
        [DataMember]
        public string XFLG_VALIDAR { get; set; }

        [DataMember]
        public string XINSPECCION_BASE { get; set; }

        [DataMember]
        public List<int> XID_INSPECTOR_OTRO { get; set; }

        [DataMember]
        public List<T_GENM_INSPECTOR> T_GENM_INSPECTORES { get; set; }

        [DataMember]
        public int XID_INSPECTOR { get; set; }

        [DataMember]
        public string XID_CIUDAD { get; set; }

        [DataMember]
        public string XID_COORDINACION_TECNICA { get; set; }

        public List<T_GENM_PERSONA_JURIDICA> T_GENM_PERSONA_JURIDICA { get; set; }

        public List<string> X_PERSONA_JURIDICA { get; set; }
        public List<string> X_GIRO { get; set; }

        [DataMember]
        public string X_INSPECTOR { get; set; }

        [DataMember]
        public string X_INSPECTOR_OTRO { get; set; }

        [DataMember]
        public string XID_TIPO_INSPECTOR_DS { get; set; }

        [DataMember]
        public string DES_ANIO { get; set; }

        [DataMember]
        public string DES_MES { get; set; }

        [DataMember]
        public string DES_RAZON_SOCIAL { get; set; }

        [DataMember]
        public string DES_AERODROMO { get; set; }

        [DataMember]
        public string DES_TIPO_INSPECCION { get; set; }

        [DataMember]
        public string XID_MES { get; set; }

        [DataMember]
        public int ID_MES { get; set; }

        [DataMember]
        public string XID_ANIO { get; set; }

        [DataMember]
        public string DES_OACI_NAV { get; set; }

        [DataMember]
        public string DES_AER_NAV { get; set; }

        [DataMember]
        public string DES_LUGAR_TRAMO { get; set; }

        [DataMember]
        public string XID_INSP_AVSEC { get; set; }

        [DataMember]
        public string USUARIO_REGISTRA_INSP { get; set; }

        [DataMember]
        public string INSPECTOR_PROGRAMA { get; set; }

        [DataMember]
        public string XFECHA_REGISTRO { get; set; }

        [DataMember]
        public int ID_OFICIO_INSPECCIONES { get; set; }

        [DataMember]
        public string NUM_OFI_PV { get; set; }


        [DataMember]
        public string XINSPECTOR_REGISTRA { get; set; }

        [DataMember]
        public string NOMBRE_INSPECTOR_REGISTRA { get; set; }

        [DataMember]
        public string DOC_SUSTENTO { get; set; }

        [DataMember]
        public string FECHA_VENCIMIENTO { get; set; }

        [DataMember]
        public string DESC_ESTADO_DIS { get; set; }

        [DataMember]
        public string DESC_CRITICIDAD { get; set; }

        [DataMember]
        public T_GENM_DISCREPANCIA o_T_GENM_DISCREPANCIA { get; set; }

        [DataMember]
        public int ITEM { get; set; }

        [DataMember]
        public string DESC_SATISFACTORIA { get; set; }

        [DataMember]
        public string DESC_CIUDAD { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }
    }
}
