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
    public partial class T_GENM_SUCESO_NO : BEPaginacion
    {
        [DataMember]
        public int ID_SUCESO_NO { get; set; }

        [DataMember]
        public int ID_TIPO_SUCESO_NO { get; set; }

        [DataMember]
        [Display(Name = "Título del Suceso")]
        public int ID_TITULO_SUCESO_NO { get; set; }

        [DataMember]
        [Display(Name = "Empresa")]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        [Display(Name = "Giro")]
        public int ID_GIRO { get; set; }

        [DataMember]
        [Display(Name = "Rap")]
        public int ID_HABILITACION { get; set; }

        [DataMember]
        [Display(Name = "Razon Social")]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        [Display(Name = "Fecha del Suceso")]
        public DateTime? FECHA_SUCESO { get; set; }

        [DataMember]
        [Display(Name = "Fecha del Reporte")]
        public DateTime? FECHA_REPORTE { get; set; }

        [DataMember]
        [Display(Name = "Hora UTC")]
        public string HORA_SUCESO { get; set; }
        
        [DataMember]
        [Display(Name = "Lugar")]
        public int ID_CIUDAD { get; set; }

        [DataMember]
        [Display(Name = "Loc/Pos")]
        public string LOCALIZACION_POSICION { get; set; }

        [DataMember]
        [Display(Name = "Número Vuelo")]
        public string NUMERO_VUELO { get; set; }

        [DataMember]
        [Display(Name = "Descripción del Suceso")]
        public string OBS_SUCESO { get; set; }

        [DataMember]
        [Display(Name = "Observación Adicional")]
        public string OBS_ADICIONAL { get; set; }

        [DataMember]
        [Display(Name = "Naturaleza Vuelo")]
        public int ID_NATURALEZA_VUELO { get; set; }

        [DataMember]
        [Display(Name = "Fase Vuelo")]
        public int ID_FASE_VUELO { get; set; }

        [DataMember]        
        public string DESC_FASE_VUELO { get; set; }

        [DataMember]
        [Display(Name = "Lugar")]
        public int ID_AERODROMO { get; set; }

        [DataMember]        
        public string NUMERO_GENERADO { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }
        
        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public List<T_GENM_GIRO> l_T_GENM_GIRO { get; set; }

        [DataMember]
        public List<T_GENM_HABILITACION> l_T_GENM_HABILITACION { get; set; }

        [DataMember]
        public List<T_MAE_NATURALEZA_VUELO> l_T_MAE_NATURALEZA_VUELO { get; set; }

        [DataMember]
        public List<T_MAE_FASE_VUELO> l_T_MAE_FASE_VUELO { get; set; }

        [DataMember]
        public List<T_MAE_AERODROMO> l_T_MAE_AERODROMO { get; set; }

        [DataMember]
        public T_GENM_NOTIFICADOR_NO o_T_GENM_NOTIFICADOR_NO { get; set; }

        [DataMember]
        public T_GENM_DATOS_BASICO_NO o_T_GENM_DATOS_BASICO_NO { get; set; }

        [DataMember]
        public T_GENM_DATOS_AMBIENTALES_NO o_T_GENM_DATOS_AMBIENTALES_NO { get; set; }

        [DataMember]
        public T_GENM_DATOS_AVES_NO o_T_GENM_DATOS_AVES_NO { get; set; }

        [DataMember]
        public T_GENM_DATOS_AERODROMO_NO o_T_GENM_DATOS_AERODROMO_NO { get; set; }

        [DataMember]
        public T_GENM_DATOS_BASICO_NAV_NO o_T_GENM_DATOS_BASICO_NAV_NO { get; set; }

        [DataMember]
        public T_GENM_DATOS_NAV_NO o_T_GENM_DATOS_NAV_NO { get; set; }

        [DataMember]
        public T_GENM_DATOS_MOTOR_NO o_T_GENM_DATOS_MOTOR_NO { get; set; }

        [DataMember]
        public T_GENM_DATOS_HELICE_NO o_T_GENM_DATOS_HELICE_NO { get; set; }

        [DataMember]
        public T_GENM_DATOS_HELICOPTERO_NO o_T_GENM_DATOS_HELICOPTERO_NO { get; set; }

        [DataMember]
        public T_GENM_DATOS_ROT_COLA_NO o_T_GENM_DATOS_ROTOR_COLA_NO { get; set; }

        [DataMember]
        public T_GENM_DATOS_ROT_PRIN_NO o_T_GENM_DATOS_ROTOR_PRINCIPAL_NO { get; set; }

        [DataMember]
        public T_GENM_DATOS_ELEMENTO_PARTE_NO o_T_GENM_DATOS_ELEMENTO_PARTE_NO { get; set; }

        [DataMember]
        public T_GENM_ACCION_CORRECTIVA_NO o_T_GENM_ACCION_CORRECTIVA_NO { get; set; }

        [DataMember]
        public T_GENM_ACCION_PREVENTIVA_NO o_T_GENM_ACCION_PREVENTIVA_NO { get; set; }

        [DataMember]
        public List<T_MAE_CAUSA_FALLO_IDS> l_T_MAE_CAUSA_FALLO_IDS { get; set; }

        [DataMember]
        public List<T_MAE_TITULO_SUCESO_NO> l_T_MAE_TITULO_SUCESO_NO { get; set; }

        [DataMember]
        public T_GENM_COMPONENTE_FALLA_NO o_T_GENM_COMPONENTE_FALLA_NO { get; set; }

        [DataMember]
        public T_GENM_DATOS_VEHICULO_NO o_T_GENM_DATOS_VEHICULO_NO { get; set; }

        [DataMember]
        public T_GENM_DATOS_LICENCIA_NO o_T_GENM_DATOS_LICENCIA_NO { get; set; }

        [DataMember]
        public List<T_MAE_DEPENDENCIA_ATS> l_T_MAE_DEPENDENCIA_ATS { get; set; }

        [DataMember]
        public string NOMBRE_EXPLOTADOR { get; set; }

        public HttpPostedFileBase[] file_archivo { get; set; }

        [DataMember]
        public List<T_GEND_ARCHIVO_SSP> l_T_GEND_ARCHIVO_SSP { get; set; }

        [DataMember]
        public List<T_GEND_CONDICION_AERONAVE_NO> l_T_GEND_CONDICION_AERONAVE_NO { get; set; }

        [DataMember]
        public List<T_MAE_SITUACION_IDS> l_T_MAE_SITUACION_IDS { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_SERVICIO_SSP> l_T_MAE_TIPO_SERVICIO_SSP { get; set; }

        [DataMember]
        public List<T_MAE_UBICACION_SUCESO> l_T_MAE_UBICACION_SUCESO { get; set; }

        [DataMember]
        public T_GENM_AFECTACION o_T_GENM_AFECTACION { get; set; }

        [DataMember]
        public T_GENM_NATURALEZA_NO o_T_GENM_NATURALEZA_NO { get; set; }
        
        [DataMember]
        public int ID_DEPENDENCIA_ATS { get; set; }

        [DataMember]
        [Display(Name = "Código Dependencia")]
        public string CODIGO_DEPENDENCIA { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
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
        public int FLG_ENVIADO { get; set; }

        [DataMember]
        [Display(Name = "Tipo Servicio")]
        public int ID_TIPO_SERVICIO_SSP { get; set; }

        [DataMember]
        public int ID_UBICACION_SUCESO { get; set; }

        [DataMember]
        public string NRO_MATRICULA { get; set; }

        [DataMember]
        public string DESC_UBICACION_SUCESO { get; set; }

        [DataMember]
        public List<T_GEND_DET_TITULO_NO> l_T_GEND_DET_TITULO_NO { get; set; }

        [DataMember]
        public string DESC_ANIO { get; set; }
    }
}
