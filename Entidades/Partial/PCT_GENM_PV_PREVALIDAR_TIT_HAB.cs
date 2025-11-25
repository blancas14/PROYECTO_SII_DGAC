using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GENM_PV_PREVALIDAR_TIT_HAB
    {
        
        public T_GENM_PV_PREVALIDAR_TIT_HAB() 
        {
            o_GEND_PV_PREVALIDAR_FILE = new T_GEND_PV_PREVALIDAR_FILE();
            LEYENDA_NUEVO_TIT_HAB = "Nueva Documentación de Título Habilitante";
            LEYENDA_ACTUALIZACION_TIT_HAB = "Actualizar documentación de Título Habilitante";
            LEYENDA_DATOS_GENERALES = "Datos Generales";
            TXT_PAIS_EMISION = "País de Emisión:";
            TXT_TIPO_ADJUNTO = "Tipo de Adjunto:";
            TXT_NUMERO_CERTIFICADO = "No. de Certificado:";
            TXT_EMISION = "Fecha de Emisión:";
            TXT_VENCIMIENTO = "Fecha de Vencimiento:";
            TXT_DOCUMENTACION_ADJUNTA = "Documentación Adjunta:";
            TXT_BTN_REGISTRAR = "Guardar";
            TXT_BTN_CANCELAR = "Cancelar";
        }
        [DataMember]
        public string XID_PV_PREVALIDAR_TIT_HAB { get; set; }
        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        public string NOMBRE_RAZON_SOCIAL { get; set; }
        [DataMember]
        public string XID_USUARIO_SOLICITANTE { get; set; }
        [DataMember]
        public string USUARIO_SOLICITANTE { get; set; }     
        [DataMember]
        [Display(Name = "País de emisión:")]
        public string XID_PAIS_EMISION { get; set; }
        [DataMember]
        [Display(Name = "País de emisión:")]
        public string PAIS_EMISION { get; set; }
        [DataMember]
        [Display(Name = "Tipo de Adjunto:")]
        public string XID_PV_CAT_PREVALI_TIPO_ADJ { get; set; }         
        [DataMember]
        [Display(Name = "Tipo de Adjunto:")]
        public string TIPO_ADJUNTO_ESP { get; set; }
        [DataMember]
        public string TIPO_ADJUNTO_ENG { get; set; }    
        [DataMember]
        public string XID_PV_PREVALIDAR_FILE { get; set; }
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
        public string XID_PV_HPREVALID_REV_ITEM { get; set; }
        [DataMember]
        public List<T_GENM_PAIS> l_T_GENM_PAIS { get; set; }
        [DataMember]
        public List<T_GEND_PV_CAT_PREVALI_TIPO_ADJ> l_T_GEND_PV_CAT_PREVALI_TIPO_ADJ { get; set; }       
        [DataMember]
        public T_GEND_PV_PREVALIDAR_FILE o_GEND_PV_PREVALIDAR_FILE { get; set; }
        [DataMember]
        public string XID_PV_HPREVALIDAR_TIT_HAB { get; set; }
        [DataMember]
        public bool FLG_INGLES { get; set; }
        [DataMember]
        public string LEYENDA_NUEVO_TIT_HAB { get; set; }
        [DataMember]
        public string LEYENDA_ACTUALIZACION_TIT_HAB { get; set; }
        [DataMember]
        public string LEYENDA_DATOS_GENERALES { get; set; }
        [DataMember]
        public string TXT_PAIS_EMISION { get; set; }
        [DataMember]
        public string TXT_TIPO_ADJUNTO { get; set; }
        [DataMember]
        public string TXT_NUMERO_CERTIFICADO { get; set; }
        [DataMember]
        public string TXT_EMISION { get; set; }
        [DataMember]
        public string TXT_VENCIMIENTO { get; set; }
        [DataMember]
        public string TXT_DOCUMENTACION_ADJUNTA { get; set; }
        [DataMember]
        public string TXT_BTN_REGISTRAR { get; set; }
        [DataMember]
        public string TXT_BTN_CANCELAR { get; set; }
    }
}
