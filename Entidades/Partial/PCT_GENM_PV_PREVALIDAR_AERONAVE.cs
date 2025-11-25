using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GENM_PV_PREVALIDAR_AERONAVE
    {
        public T_GENM_PV_PREVALIDAR_AERONAVE() 
        {
            LEYENDA_NUEVO_AERONAVE = "Nueva Documentación de Aeronave";
            LEYENDA_ACTUALIZACION_AERONAVE = "Actualizar Documentación de Aeronave";
            LEYENDA_DATOS_GENERALES = "Datos Generales:";
            TXT_FABRICANTE = "Fabricante:";
            TXT_MODELO = "Modelo:";
            TXT_MATRICULA = "Matrícula:";
            TXT_PESO_BASICO_VACIO = "Peso Básico Vacío:";
            TXT_CERTIFICADO_MATRICULA = "Certificado de Matrícula:";
            TXT_CERTIFICADO_AERONAVEGABILIDAD = "Certificado de Aeronavegabilidad:";
            TXT_SEGURO_AERONAVE = "Seguro de la aeronave:";
            TXT_EMISION = "Emisión:";
            TXT_VENCIMIENTO = "Vencimiento:";        
            TXT_BTN_REGISTRAR = "Guardar";
            TXT_BTN_CANCELAR = "Cancelar";
            L_GEND_PV_PREVALIDAR_FILE = new List<T_GEND_PV_PREVALIDAR_FILE>();
        }
        [DataMember]
        public string XID_PV_PREVALIDAR_AERONAVE { get; set; }
        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        public string NOMBRE_RAZON_SOCIAL { get; set; }
        [DataMember]
        public string XID_USUARIO_SOLICITANTE { get; set; }
        [DataMember]
        public string USUARIO_SOLICITANTE { get; set; }    
        [DataMember]
        public string XID_PV_PREVALIDAR_OPSPECS { get; set; }
        [DataMember]
        [Display(Name = "Fabricante")]
        public string XID_FABRICANTE_PA { get; set; }
        [DataMember]
        [Display(Name = "Fabricante:")]
        public string FABRICANTE_PA { get; set; }
        [DataMember]
        [Display(Name = "Modelo")]
        public string XID_MODELO_TIPO_AERONAVE_PA { get; set; }
        [DataMember]
        [Display(Name = "Modelo:")]
        public string MODELO_TIPO_AERONAVE_PA { get; set; }
        [DataMember]
        public string XID_SITUACION_AERONAVE { get; set; }
        [DataMember]
        public string SITUACION_AERONAVE { get; set; }      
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
        public bool FLG_VINCULADO_A_OPSPECS { get; set; }
        [DataMember]
        public List<T_GENM_FABRICANTE_PA> l_T_GENM_FABRICANTE_PA { get; set; }
        [DataMember]
        public List<T_MAE_MODELO_TIPO_AERONAVE_PA> l_T_MAE_MODELO_TIPO_AERONAVE_PA { get; set; }
        [DataMember]
        public List<T_GEND_PV_PREVALIDAR_FILE> L_GEND_PV_PREVALIDAR_FILE { get; set; }
        [DataMember]
        public T_GEND_PV_PREVALIDAR_FILE o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA { get; set; }
        [DataMember]
        public T_GEND_PV_PREVALIDAR_FILE o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD { get; set; }
        [DataMember]
        public T_GEND_PV_PREVALIDAR_FILE o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE { get; set; }
        [DataMember]
        public string XID_PV_HPREVALIDAR_AERONAVE { get; set; }
        [DataMember]
        public bool FLG_INGLES { get; set; }
        [DataMember]
        public string LEYENDA_NUEVO_AERONAVE { get; set; }
        [DataMember]
        public string LEYENDA_ACTUALIZACION_AERONAVE { get; set; }
        [DataMember]
        public string LEYENDA_DATOS_GENERALES { get; set; }
        [DataMember]
        public string TXT_FABRICANTE { get; set; }
        [DataMember]
        public string TXT_MODELO { get; set; }
        [DataMember]
        public string TXT_MATRICULA { get; set; }
        [DataMember]
        public string TXT_PESO_BASICO_VACIO { get; set; }
        [DataMember]
        public string TXT_CERTIFICADO_MATRICULA { get; set; }
        [DataMember]
        public string TXT_CERTIFICADO_AERONAVEGABILIDAD { get; set; }
        [DataMember]
        public string TXT_SEGURO_AERONAVE { get; set; }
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
