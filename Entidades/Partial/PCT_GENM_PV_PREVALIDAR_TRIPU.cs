using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GENM_PV_PREVALIDAR_TRIPU
    {
        public T_GENM_PV_PREVALIDAR_TRIPU() 
        {
            LEYENDA_NUEVO_TRIPULANTE = "Nueva Documentación de Tripulante";
            LEYENDA_ACTUALIZACION_TRIPULANTE = "Actualizar Documentación de Tripulante";
            LEYENDA_DATOS_GENERALES = "Datos Generales";
            TXT_PAIS_EMISION = "País de Emisión:";
            TXT_TIPO_LICENCIA = "Tipo de Licencia:";
            TXT_NUMERO_LICENCIA = "Número de Licencia:";      
            TXT_NOMBRES = "Nombres:";
            TXT_APELLIDO_PATERNO = "Apellido Paterno:";
            TXT_APELLIDO_MATERNO = "Apellido Materno:";
            TXT_LICENCIA = "Licencia:";
            TXT_APTO_MEDICO = "Apto Médico:";
            TXT_COMPETENCIA_LINGUISTICA = "Competencia Lingüistica:";
            TXT_EMISION = "Emisión:";
            TXT_VENCIMIENTO = "Vencimiento:";
            TXT_BTN_REGISTRAR = "Guardar";
            TXT_BTN_CANCELAR = "Cancelar";
        }
        [DataMember]
        public string XID_PV_PREVALIDAR_TRIPU { get; set; }
        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        public string NOMBRE_RAZON_SOCIAL { get; set; }
        [DataMember]
        public string XID_USUARIO_SOLICITANTE { get; set; }
        [DataMember]
        public string USUARIO_SOLICITANTE { get; set; }
        [DataMember]
        [Display(Name = "Pais de Emision")]
        public string XID_PAIS_EMISION { get; set; }
        [DataMember]
        [Display(Name = "Pais de Emision")]
        public string PAIS_EMISION { get; set; }
        [DataMember]
        public string XID_LICENCIA { get; set; }
        [DataMember]
        [Display(Name = "Tipo de Licencia")]
        public string XID_TIPO_LICENCIA { get; set; }
        [DataMember]
        [Display(Name = "Tipo de Licencia")]
        public string TIPO_LICENCIA_ESP { get; set; }
        [DataMember]
        public string TIPO_LICENCIA_ENG { get; set; }       
        [DataMember]
        public string XID_PERSONAL_AERONAUTICO { get; set; }
        [DataMember]
        public string XID_PERSONA_NATURAL { get; set; }
        [DataMember]
        [Display(Name = "Nombre Completo")]
        public string NOMBRE_COMPLETO { get; set; }       
        [DataMember]
        public string XID_PV_ESTADO_PREVALIDACION { get; set; }
        [DataMember]
        public string ESTADO_PREVALIDACION_ESP { get; set; }
        [DataMember]
        public string ESTADO_PREVALIDACION_ENG { get; set; }
        [DataMember]
        public string OBSERVACIONES { get; set; }
        [DataMember]
        public string USUARIO_REG { get; set; }
        [DataMember]
        public string STR_FEC_REG { get; set; }
        [DataMember]
        public List<T_MAE_TIPO_LICENCIA> l_T_MAE_TIPO_LICENCIA { get; set; }
        [DataMember]
        public List<T_MAE_TIPO_FUNCION> l_T_MAE_TIPO_FUNCION { get; set; }
        [DataMember]
        public List<T_GENM_PAIS> l_T_GENM_PAIS { get; set; }
        //[DataMember]
        //public List<T_GEND_PV_PREVALIDAR_FILE> l_GEND_PV_PREVALIDAR_FILE { get; set; }
        [DataMember]
        public T_GEND_PV_PREVALIDAR_FILE o_GEND_PV_PREVALIDAR_FILE_LICENCIA { get; set; }
        [DataMember]
        public T_GEND_PV_PREVALIDAR_FILE o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO { get; set; }
        [DataMember]
        public T_GEND_PV_PREVALIDAR_FILE o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA { get; set; }
        [DataMember]
        public string XID_PV_HPREVALIDAR_TRIPU { get; set; }
        [DataMember]
        public bool FLG_INGLES { get; set; }
        [DataMember]
        public string LEYENDA_NUEVO_TRIPULANTE { get; set; }
        [DataMember]
        public string LEYENDA_ACTUALIZACION_TRIPULANTE { get; set; }
        [DataMember]
        public string LEYENDA_DATOS_GENERALES { get; set; }
        [DataMember]
        public string TXT_PAIS_EMISION { get; set; }
        [DataMember]
        public string TXT_TIPO_LICENCIA { get; set; }
        [DataMember]
        public string TXT_NUMERO_LICENCIA { get; set; }
        [DataMember]
        public string TXT_NOMBRES { get; set; }
        [DataMember]
        public string TXT_APELLIDO_PATERNO { get; set; }
        [DataMember]
        public string TXT_APELLIDO_MATERNO { get; set; }
        [DataMember]
        public string TXT_LICENCIA { get; set; }
        [DataMember]
        public string TXT_APTO_MEDICO { get; set; }
        [DataMember]
        public string TXT_COMPETENCIA_LINGUISTICA { get; set; }
        [DataMember]
        public string TXT_EMISION { get; set; }
        [DataMember]
        public string TXT_VENCIMIENTO { get; set; }
        [DataMember]
        public string TXT_BTN_REGISTRAR { get; set; }
        [DataMember]
        public string TXT_BTN_CANCELAR { get; set; }
        [DataMember]
        public string OUT_FLG_RESULT { get; set; }
        [DataMember]
        public string OUT_MESSAGE { get; set; }
    }
}
