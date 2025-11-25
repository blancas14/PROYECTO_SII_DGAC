using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PLAN_VIGI_ANUAL_DS
    {
        [DataMember]
        public string XID_PLAN_VIGI_ANUAL_DS { get; set; }
        [DataMember]
        public string XID_PLAN_VIGILANCIA_DS { get; set; }
        [DataMember]
        public string XID_ANO { get; set; }
        [DataMember]
        public string XID_DIRECCION_COORDINACION { get; set; }
        [DataMember]
        public string XID_MES { get; set; }
        [DataMember]
        public string XFLG_NACIONAL { get; set; }
        [DataMember]
        public string XID_TIPO_LUGAR_DS { get; set; }
        [DataMember]
        [Display(Name = "Estado")]
        public string XID_ESTADO_PLAN_VIGI_ANUALDS { get; set; }
        [DataMember]
        public string XFLG_PLANIFICADO { get; set; }
        [DataMember]
        public string XFLG_CUMPLIDO { get; set; }
        [DataMember]
        public string XID_COORDITECGIRO_TIPINSPEC { get; set; }
        [DataMember]
        public string XID_TIPO_INSPECCION { get; set; }
        [DataMember]
        public string XID_COORDINACIONTEC_GIRO { get; set; }
        [DataMember]
        public string XID_GIRO { get; set; }
        [DataMember]
        public string XID_LUGAR { get; set; }
        [DataMember]
        public string XID_AERODROMO { get; set; }
        [DataMember]
        public string XID_HELIPUERTO { get; set; } 
        [DataMember]
        [Display(Name = "Distrito")]
        public string XID_DISTRITO { get; set; }
        [DataMember]
        public string XID_TIPO_ACTIVIDAD_DS { get; set; }
        [DataMember]
        public string XID_HABILITACION { get; set; }
        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        public string XID_COORDINACION_TECNICA { get; set; }
        [DataMember]
        public string XID_CIUDAD { get; set; }
        [DataMember]
        [Display(Name = "Aerodromo")]
        public string XAERODROMO { get; set; }
        [DataMember]
        [Display(Name = "Helipuerto")]
        public string XHELIPUERTO { get; set; }
        [DataMember]
        [Display(Name = "Provincia")]
        public string XPROVINCIA { get; set; }
        [DataMember]
        [Display(Name = "Departamento")]
        public string XDEPARTAMENTO { get; set; }
        [DataMember]
        public string DESCRIPCION_LUGAR { get; set; }
        [DataMember]
        public string DESCRIPCION_MES { get; set; }
        [DataMember]
        public string XCIUDAD { get; set; }
        [DataMember]
        public string DESCRIPCION_ANO { get; set; }
        [DataMember]
        public string DESCRIPCION_INSPECCION { get; set; }
        [DataMember]
        public string DESCRIPCION_ESTADO { get; set; }
        [DataMember]
        public string DESCRIPCION_GIRO { get; set; }
        [DataMember]
        public int ASIGNADO { get; set; }
        [DataMember]
        public string XFLG_REPROGRAMADO { get; set; }
        public string XID_PLAN_VIGI_ANUAL_DS_REP { get; set; }


        [DataMember]
        [Display(Name = "Cantidad")]
        public int CANT_INSPECCION { get; set; }

        [DataMember]
        public List<T_MAE_MES> l_T_Mae_Mes { get; set; }
        [DataMember]
        public List<T_MAE_TIPO_LUGAR_DS> l_T_Mae_Tipo_Lugar_DS { get; set; }
        [DataMember]
        public List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_T_Mae_Estado_Plan_Vigi_AnualDS { get; set; }
        [DataMember]
        public List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion { get; set; }
        [DataMember]
        public List<T_MAE_AERODROMO> l_T_Mae_Aerodromo { get; set; }
        [DataMember]
        public List<T_GENM_HELIPUERTO> l_T_Genm_Helipuerto { get; set; }
        [DataMember]
        public List<T_GENM_DEPARTAMENTO> l_T_Genm_Departamento { get; set; }
        [DataMember]
        public List<T_GENM_PROVINCIA> l_T_Genm_Provincia { get; set; }
        [DataMember]
        public List<T_GENM_DISTRITO> l_T_Genm_Distrito { get; set; }

        [DataMember]
        public List<T_GENM_GIRO> T_GENM_GIRO { get; set; }

        [DataMember]
        [Display(Name = "Giro")]
        public string XID_GIROS { get; set; }

        [DataMember]
        public bool FLG_RESULTADO { get; set; }

        [DataMember]
        public string DESCRIPCION_AERODROMO { get; set; }

        [DataMember]
        public string DESCRIPCION_HELIPUERTO { get; set; }

        [DataMember]
        public string DESCRIPCION_CIUDAD { get; set; }

        [DataMember]
        public string XID_ACTIVIDAD_DS { get; set; }
                
        [DataMember]
        public string DESCRIPCION_RAZON_SOCIAL { get; set; }

        [DataMember]
        public T_GENM_PLAN_VIGILANCIA_DS datosPlanVigilanciaDS { get; set; }
        [DataMember]
        public T_GENM_GIRO datosGiro { get; set; }
        [DataMember]
        public T_GENM_HABILITACION datosHabilitacion { get; set; }
        [DataMember]
        public T_GENM_PERSONA_JURIDICA datosPersonaJuridica { get; set; }
        [DataMember]
        public T_MAE_TIPO_INSPECCION datosTipoInspeccion { get; set; }
        [DataMember]
        public T_MAE_TIPO_ACTIVIDAD_DS datosTipoActividadDS { get; set; }
        [DataMember]
        public T_MAE_AERODROMO datosAerodromos { get; set; }
        [DataMember]
        public T_GENM_HELIPUERTO datosHelipuerto { get; set; }
        [DataMember]
        public List<T_GENM_INSPECCION> listaInspecciones { get; set; }
        [DataMember]
        public T_GENM_CIUDAD datosCiudad { get; set; }
        [DataMember]
        public int ID_INSPECTOR { get; set; }
        [DataMember]
        public int ID_INSPECTOR_CUMPLIDO { get; set; }
        [DataMember]
        public string XFLG_CUMPLIDO_INSPECTOR { get; set; }
      
        [DataMember]
        public int INSPECTOR_PROGRAMA { get; set; }

        [DataMember]
        public int INSPECTOR_CUMPLE { get; set; }

        [DataMember]
        public string XID_INSPECTOR { get; set; }

        [DataMember]
        public DateTime FECHA_INICIAL { get; set; }

        [DataMember]
        public DateTime FECHA_FINAL { get; set; }

        [DataMember]
        public List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Inspecciones_No_Cumplidas { get; set; }

        [DataMember]
        public string LOGIN { get; set; }

        [DataMember]
        public string ESTADO_INSPECCION { get; set; }

        [DataMember]
        public int ID_FILTRO { get; set; }

        [DataMember]
        public string DESCRIPCION_HABILITACION { get; set; }

        [DataMember]
        public string DESCRIPCION_TIPO_INSPECCION { get; set; }

        [DataMember]
        public T_GENM_INSPECCION_LISTA_DSA T_Genm_Inspeccion_Lista { get; set; }

        [DataMember]
        public string DESC_FECHA_INSPECCION { get; set; }

        [DataMember]
        public int NUMERO_OI { get; set; }

        [DataMember]
        public string NUMERO_GENERADO { get; set; }

        [DataMember]
        public string OACI_AERODROMO { get; set; }

        [DataMember]
        public string OACI_HELIPUERTO { get; set; }

        [DataMember]
        public string DESC_FECHA_VENCIMIENTO { get; set; }

        [DataMember]
        public string ESTADO_DISCREPANCIA { get; set; }

        [DataMember]
        public string DESC_FECHA_OFICIO { get; set; }

        [DataMember]
        public int ID_OFICIO_INSPECCION { get; set; }

        [DataMember]
        public int URL_VALIDACION { get; set; }

        [DataMember]
        public string DESC_EMPRESA { get; set; }

        [DataMember]
        public List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_GENM_PLAN_VIGI_ANUAL_DS { get; set; }

    }
}
