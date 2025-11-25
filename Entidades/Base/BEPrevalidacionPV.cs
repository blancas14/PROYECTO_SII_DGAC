using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public class BEPrevalidacionPV : BEPaginacion
    {
        public BEPrevalidacionPV() 
        {
            LEYENDA_GENERAL = "Gestión de Prevalidación de Documentación";
            LEYENDA_TITULO_HABILITANTE = "Título Habilitante";
            LEYENDA_ESPECIFICACION_OPERACION = "Especificaciones de Operación (OPSSPECS)";
            LEYENDA_AERONAVE = "Información de la flota de aeronaves";
            LEYENDA_PERSONAL_AERONAUTICO = "Información del Personal Aeronáutico";
            LEYENDA_DETALLE_DOCUMENTACION = "Detalle de la Documentación";
            LEYENDA_HISTORICO_DOCUMENTACION = "Histórico de la Documentación";
            LEYENDA_DETALLE_CERTIFICADO_MATRICULA = "Detalle del Certificado de Matrícula";
            LEYENDA_DETALLE_CERTIFICADO_AERONAVEGABILIDAD = "Detalle del Certificado de Aeronavegabilidad";
            LEYENDA_DETALLE_SEGURO_AERONAVE = "Detalle del seguro de la Aeronave";
            LEYENDA_DETALLE_LICENCIA = "Detalle de Licencia";
            LEYENDA_DETALLE_APTO_MEDICO = "Detalle del Apto Médico";
            LEYENDA_DETALLE_COMPETENCIA_LINGUISTICA = "Detalle de la Competencia Lingüística";
            TXT_CRITERIOS_BUSQUEDA = "Criterios de Búsqueda";
            TXT_BUSCAR = "Buscar";
            TXT_LIMPIAR = "Limpiar";
            TXT_CORRELATIVO = "Correlativo:";
            TXT_TIPO_AERONAVE = "Tipo de aeronave:";
            TXT_MATRICULA = "Matrícula:";
            TXT_NOMBRE = "Nombre:";
            TXT_APELLIDO_PATERNO = "Apellido Paterno:";
            TXT_APELLIDO_MATERNO = "Apellido Materno:";
            TXT_INFORMACION_SOLICITUD = "Información de la solicitud";
            TXT_BTN_REGISTRAR_TIT_HAB = "Registrar Nuevo Título Habilitante";
            TXT_BTN_ACTUALIZAR_TIT_HAB = "Actualizar documentación de Título Habilitante";
            TXT_BTN_REGISTRAR_OPSPECS = "Registrar Nueva Especificación de Operación";
            TXT_BTN_ACTUALIZAR_OPSPECS = "Actualizar documentación de Especificación de Operación";
            TXT_BTN_REGISTRAR_AERONAVE = "Registrar Nueva Aeronave";
            TXT_BTN_ACTUALIZAR_AERONAVE = "Actualizar documentación de Aeronave";
            TXT_BTN_REGISTRAR_TRIPULANTE = "Registrar Nuevo Personal Aeronáutico";
            TXT_BTN_ACTUALIZAR_TRIPULANTE = "Actualizar documentación de Personal Aeronáutico";          
        }
        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        public string XID_USUARIO_SOLICITANTE { get; set; }
        [DataMember]
        public string USUARIO_SOLICITANTE { get; set; }
        [DataMember]
        public string XID_USUARIO { get; set; }
        [DataMember]
        public int ID_USUARIO { get; set; }
        [DataMember]
        public bool FLG_PERFIL_PREVALIDACION_ADMIN { get; set; }
        [DataMember]
        public bool FLG_PERFIL_PREVALIDACION_OPERADOR { get; set; }
        [DataMember]
        public bool FLG_INGLES { get; set; }
        [DataMember]
        public bool FLG_HISTORICO { get; set; }
        [DataMember]
        public bool FLG_CERTIFICADO_MATRICULA { get; set; }
        [DataMember]
        public bool FLG_CERTIFICADO_AERONAVEGABILIDAD{ get; set; }
        [DataMember]
        public bool FLG_SEGURO_AERONAVE { get; set; }
        [DataMember]
        public bool FLG_LICENCIA { get; set; }
        [DataMember]
        public bool FLG_APTO_MEDICO { get; set; }
        [DataMember]
        public bool FLG_COMPETENCIA_LINGUISTICA { get; set; }
        [DataMember]
        [Display(Name = "Operador:")]
        public string NOMBRE_RAZON_SOCIAL { get; set; }
        [DataMember]
        [Display(Name = "País de emisión:")]
        public string PAIS_EMISION { get; set; }
        [DataMember]
        public int ID_CATEGORIA { get; set; }
        [DataMember]
        [Display(Name = "Categoría:")]
        public string CATEGORIA { get; set; }
        [DataMember]
        [Display(Name = "Observación:")]
        public string OBSERVACION { get; set; }
        [DataMember]
        [Display(Name = "Fecha de derivación:")]
        public string FECHA_DERIVACION { get; set; }
        [DataMember]
        public T_GENM_PV_PREVALIDAR_TIT_HAB o_GENM_PV_PREVALIDAR_TIT_HAB { get; set; }
        [DataMember]
        public T_GENM_PV_PREVALIDAR_OPSPECS o_GENM_PV_PREVALIDAR_OPSPECS { get; set; }
        [DataMember]
        public T_GENM_PV_PREVALIDAR_AERONAVE o_GENM_PV_PREVALIDAR_AERONAVE { get; set; }
        [DataMember]
        public T_GENM_PV_PREVALIDAR_TRIPU o_GENM_PV_PREVALIDAR_TRIPU { get; set; }
        [DataMember]
        [Display(Name = "Área a derivar:")]
        public string XID_PV_AREA_EVALUACION { get; set; }
        [DataMember]
        public List<T_MAE_PV_AREA_EVALUACION> l_MAE_PV_AREA_EVALUACION { get; set; }
        [DataMember]
        [Display(Name = "Colaborador:")]
        public string XID_PV_AUTOR_EVALUACION { get; set; }
        [DataMember]
        public List<T_GENM_PV_AUTOR_EVALUACION> l_GENM_PV_AUTOR_EVALUACION { get; set; }
        [DataMember]
        public List<T_GENM_PV_DERIVACION_PREVALID> l_GENM_PV_DERIVACION_PREVALID { get; set; }
        [DataMember]
        public List<T_GENM_PV_PREVALIDAR_TIT_HAB> l_GENM_PV_PREVALIDAR_TIT_HAB { get; set; }
        [DataMember]
        public string XID_PV_DERIVACION_PREVALID { get; set; }
        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }
        #region TEXTOS DEL INDEX
        [DataMember]
        public string LEYENDA_GENERAL { get; set; }
        [DataMember]
        public string LEYENDA_TITULO_HABILITANTE { get; set; }
        [DataMember]
        public string LEYENDA_ESPECIFICACION_OPERACION { get; set; }
        [DataMember]
        public string LEYENDA_AERONAVE { get; set; }
        [DataMember]
        public string LEYENDA_PERSONAL_AERONAUTICO { get; set; }
        [DataMember]
        public string TXT_CRITERIOS_BUSQUEDA { get; set; }
        [DataMember]
        public string TXT_BUSCAR { get; set; }
        [DataMember]
        public string TXT_LIMPIAR { get; set; }
        [DataMember]
        public string TXT_CORRELATIVO { get; set; }
        [DataMember]
        public string TXT_TIPO_AERONAVE { get; set; }
        [DataMember]
        public string TXT_MATRICULA { get; set; }
        [DataMember]
        public string TXT_NOMBRE { get; set; }
        [DataMember]
        public string TXT_APELLIDO_PATERNO { get; set; }
        [DataMember]
        public string TXT_APELLIDO_MATERNO { get; set; }
        [DataMember]
        public string TXT_BTN_REGISTRAR_TIT_HAB { get; set; }
        [DataMember]
        public string TXT_BTN_ACTUALIZAR_TIT_HAB { get; set; }
        [DataMember]
        public string TXT_BTN_REGISTRAR_OPSPECS { get; set; }
        [DataMember]
        public string TXT_BTN_ACTUALIZAR_OPSPECS { get; set; }
        [DataMember]
        public string TXT_BTN_REGISTRAR_AERONAVE { get; set; }
        [DataMember]
        public string TXT_BTN_ACTUALIZAR_AERONAVE { get; set; }
        [DataMember]
        public string TXT_BTN_REGISTRAR_TRIPULANTE { get; set; }
        [DataMember]
        public string TXT_BTN_ACTUALIZAR_TRIPULANTE { get; set; }   
        [DataMember]
        public string LEYENDA_DETALLE_DOCUMENTACION { get; set; }
        [DataMember]
        public string LEYENDA_HISTORICO_DOCUMENTACION { get; set; }
        [DataMember]
        public string LEYENDA_DETALLE_CERTIFICADO_MATRICULA { get; set; }
        [DataMember]
        public string LEYENDA_DETALLE_CERTIFICADO_AERONAVEGABILIDAD { get; set; }
        [DataMember]
        public string LEYENDA_DETALLE_SEGURO_AERONAVE { get; set; }
        [DataMember]
        public string LEYENDA_DETALLE_LICENCIA { get; set; }
        [DataMember]
        public string LEYENDA_DETALLE_APTO_MEDICO { get; set; }
        [DataMember]
        public string LEYENDA_DETALLE_COMPETENCIA_LINGUISTICA { get; set; }
        [DataMember]
        public string TXT_INFORMACION_SOLICITUD { get; set; }
        #endregion
    }
}
