using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_INSPECCION_LISTA_DSA
    {
        [DataMember]
        public int ID_INSPECCION_LISTA_DSA { get; set; }

        [DataMember]
        public int ID_LISTA_VERIFICACION_DSA { get; set; }

        [DataMember]
        public int ID_TIPO_LUGAR { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public int ID_GIRO { get; set; }

        [DataMember]
        public int ID_HABILITACION { get; set; }

        [DataMember]
        public int ID_TIPO_INSPECCION { get; set; }

        [DataMember]
        public int ID_AERODROMO { get; set; }

        [DataMember]
        public int ID_HELIPUERTO { get; set; }

        [DataMember]
        public int ID_CIUDAD { get; set; }

        [DataMember]
        public int ID_TIPO_ACTIVIDAD_DS { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public int ID_PLAN_VIGILANCIA_DS { get; set; }

        [DataMember]
        public int ID_PLAN_VIGI_ANUAL_DS { get; set; }

        [DataMember]
        public int ID_ACTIVIDAD_DS { get; set; }

        [DataMember]
        public int ID_INSPECCION { get; set; }

        [DataMember]
        public int ID_PAIS { get; set; }

        [DataMember]
        public int ID_LUGAR_CIUDAD { get; set; }

        [DataMember]
        public int ID_DEPARTAMENTO { get; set; }

        [DataMember]
        public int ID_PROVINCIA { get; set; }

        [DataMember]
        public int ID_DISTRITO { get; set; }

        [DataMember]
        public int ID_INSPECTOR { get; set; }

        [DataMember]
        public int ID_INSPECTOR_REGISTRA { get; set; }

        [DataMember]
        public int ID_LUGAR_INICIO { get; set; }

        [DataMember]
        public int ID_LUGAR_FIN { get; set; }

        [DataMember]
        public int ID_TIPO_CALIFICACION { get; set; }

        [DataMember]
        public int ID_TIPO_APROBACION { get; set; }

        [DataMember]
        public T_GENM_LISTA_VERIFICACION_DSA o_T_GENM_LISTA_VERIFICACION_DSA { get; set; }

        [DataMember]
        public List<T_GEND_LISTA_ASOCIADA_DSA> l_T_GEND_LISTA_ASOCIADA_DSA { get; set; }

        [DataMember]
        public T_GEND_ACTIVIDAD_DS o_T_GEND_ACTIVIDAD_DS { get; set; }

        [DataMember]
        public List<T_GENM_CONTENIDO_LISTA_DSA> l_T_GENM_CONTENIDO_LISTA_DSA { get; set; }

        [DataMember]
        public List<T_GENM_CONTENIDO_LISTA_DSA> l_T_GENM_CONTENIDO_LISTA_DSA_OTRO { get; set; }

        [DataMember]
        public List<T_GENM_DATOS_LISTA_DSA> l_T_GENM_DATOS_LISTA_DSA { get; set; }

        [DataMember]
        public List<T_GEND_DET_CONTENEDOR_DSA> l_T_GEND_DET_CONTENEDOR_DSA { get; set; }

        [DataMember]
        public List<T_GEND_ITEM_LIST_CONTENEDOR> l_T_GEND_ITEM_LIST_CONTENEDOR { get; set; }

        [DataMember]
        [Display(Name = "Fecha Inspección")]
        public DateTime? FECHA_INSPECCION { get; set; }

        [DataMember]
        public List<T_GENM_AERONAVE_PA> T_GENM_AERONAVE_PA { get; set; }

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
        public List<T_GENM_PAIS> T_GENM_PAIS { get; set; }

        [DataMember]
        public List<T_GENM_CIUDAD> T_GENM_CIUDAD { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_CALIFICACION> T_MAE_TIPO_CALIFICACION { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_APROBACION> T_MAE_TIPO_APROBACION { get; set; }
        
        [DataMember]
        public List<T_GENM_COORDINACION_TECNICA> T_GENM_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public List<T_GENM_INSPECTOR> T_GENM_INSPECTOR { get; set; }

        [DataMember]
        public List<T_GENM_INSPECTOR> T_GENM_INSPECTOR_BASE { get; set; }

        /*INFORMACION DE AERONAVES*/
        [DataMember]
        public T_GENM_INSPECCION_AERONAVE o_GENM_INSPECCION_AERONAVE { get; set; }
        
        /*INFORMACION DEL PERSONAL AERONAUTICO*/
        [DataMember]
        public T_GEND_TRIPULANTE_INSPECCION o_GEND_TRIPULANTE_INSPECCION { get; set; }

        [DataMember]
        public List<T_GEND_TRIPULANTE_INSPECCION > l_GEND_TRIPULANTE_INSPECCION { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_LICENCIA> T_MAE_TIPO_LICENCIA { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_DOCUMENTO> T_MAE_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public List<T_GENM_CARGO> T_GENM_CARGO { get; set; }

        /*INFORMACION DEL PERSONAL REPRESENTANTE*/
        [DataMember]
        public T_GEND_RESPONSABLE_INSPECCION o_GEND_RESPONSABLE_INSPECCION { get; set; }

        [DataMember]
        public List<T_GEND_RESPONSABLE_INSPECCION> l_GEND_RESPONSABLE_INSPECCION { get; set; }

        [DataMember]
        public List<T_MAE_RESULTADO_LISTA_DSA> l_MAE_RESULTADO_LISTA_DSA { get; set; }

        [DataMember]
        public List<T_MAE_MODELO_TIPO_AERONAVE_PA> T_MAE_MODELO_TIPO_AERONAVE_PA { get; set; }

        [DataMember]
        public List<T_GEND_PERSONAL_INSPECCION> l_T_GEND_PERSONAL_INSPECCION { get; set; }

        [DataMember]
        public T_GEND_PERSONAL_INSPECCION o_GEND_PERSONAL_INSPECCION { get; set; }


        [DataMember]
        [Required]
        public List<int> ID_MODELOS { get; set; }

        /*INFORMACION DISCREPANCIAS*/
        [DataMember]
        public T_GENM_DISCREPANCIA o_T_GENM_DISCREPANCIA { get; set; }

        /*firma inspector*/
        [DataMember]
        public T_GEND_FIRMA_INSP_LISTA_DSA o_T_GEND_FIRMA_INSP_LISTA_DSA { get; set; }

        [DataMember]
        public List<T_GEND_FIRMA_INSP_LISTA_DSA> l_GEND_FIRMA_INSP_LISTA_DSA { get; set; }

        [DataMember]
        public string OBSERVACION_INSPECCION { get; set; }

        [DataMember]
        [Display(Name = "La Inspección tiene discrepancias?")]
        public bool FLG_SATISFACTORIA { get; set; }

        /*INFORMACION OFICIO*/
        [DataMember]
        public T_GENM_OFICIO_INSPECCION o_T_GENM_OFICIO_INSPECCION { get; set; }

        [DataMember]
        [Display(Name = "Activo?")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public string HORA_INICIO { get; set; }

        public HttpPostedFileBase[] file_evidencia { get; set; }

        public T_GEND_FIRMA_INSPECCIONADO o_T_GEND_FIRMA_INSPECCIONADO { get; set; }

        [DataMember]
        public string NUMERO_GEN { get; set; }

        [DataMember]
        public string ANIO_GEN { get; set; }

        [DataMember]
        public int NUMERO_OI { get; set; }

        [DataMember]
        public string LATITUD_GD { get; set; }

        [DataMember]
        public string LONGITUD_GD { get; set; }

        [DataMember]
        public string LATITUD_GMS { get; set; }

        [DataMember]
        public string LONGITUD_GMS { get; set; }

        [DataMember]
        public byte[] CODGO_QR { get; set; }

        [DataMember]
        public int ID_MES { get; set; }

        [DataMember]
        public int ID_ANIO { get; set; }

        [DataMember]
        public int ID_DIRECCION_COORDINACION { get; set; }

        [DataMember]
        public int DESC_ANIO_PV { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public List<T_MAE_BUSQUEDA_LV> l_T_MAE_BUSQUEDA_LV { get; set; }

        [DataMember]
        public List<T_GENM_ORIENTACION_LV> l_T_GENM_ORIENTACION_LV { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_ORIENTACION_LV> l_T_MAE_TIPO_ORIENTACION_LV { get; set; }

        [DataMember]
        [Display(Name = "Evaluador(es)")]
        public List<int> ID_INSPECTOR_COLABORADOR { get; set; }

        [DataMember]
        [Display(Name = "Evaluador(es)")]
        public string XID_INSPECTOR_COLABORADOR { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_CUMPLIMIENTO> l_T_MAE_TIPO_CUMPLIMIENTO { get; set; }

        [DataMember]
        public List<T_GENM_TIPO_MODALIDAD> l_T_GENM_TIPO_MODALIDAD { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_ENTREVISTA> l_T_MAE_TIPO_ENTREVISTA { get; set; }

        [DataMember]
        public List<T_MAE_UMBRAL_LV> l_T_MAE_UMBRAL_LV { get; set; }

        [DataMember]
        public List<T_GEND_ORI_PEL_IDR> l_T_GEND_ORI_PEL_IDR { get; set; }

        [DataMember]
        public int ID_TIPO_MODALIDAD { get; set; }

        [DataMember]
        public int NRO_PERSONAL { get; set; }

        [DataMember]
        public int ID_TIPO_ENTREVISTA { get; set; }
        
    }
}
