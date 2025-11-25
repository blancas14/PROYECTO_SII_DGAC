using dotless.Core.Parser.Tree;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Xml.Linq;

namespace Entidades
{
    public partial class T_GENM_PV_DERIVACION_PREVALID
    {
        public T_GENM_PV_DERIVACION_PREVALID() { }
        [DataMember]
        public string XID_PV_DERIVACION_PREVALID { get; set; }
        [DataMember]
        public string XID_PV_PREVALIDAR_REV_ITEM { get; set; }
        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        [Display(Name = "Operador:")]
        public string NOMBRE_RAZON_SOCIAL { get; set; }
        [DataMember]
        public string XID_USUARIO_SOLICITANTE { get; set; }
        [DataMember]
        public string USUARIO_SOLICITANTE { get; set; }
        [DataMember]
        public string XID_USUARIO_ORIGEN { get; set; }
        [DataMember]
        public string USUARIO_ORIGEN { get; set; }
        [DataMember]
        public string XID_PV_AREA_EVALUACION { get; set; }
        [DataMember]
        [Display(Name = "Área de Evaluación:")]
        public string AREA_EVALUACION { get; set; }
        [DataMember]
        public string XID_USUARIO_DESTINO { get; set; }
        [DataMember]
        public string USUARIO_DESTINO { get; set; }
        [DataMember]
        [Display(Name = "Tipo de Adjunto:")]
        public string XID_PV_CAT_PREVALI_TIPO_ADJ { get; set; }
        [DataMember]
        public int ID_PV_CATEGORIA_PREVALIDAR { get; set; }
        [DataMember]
        public string XID_PV_CATEGORIA_PREVALIDAR { get; set; }
        [DataMember]
        public string CATEGORIA { get; set; }
        [DataMember]
        public int ID_PV_TIPO_ADJUNTO { get; set; }
        [DataMember]
        public string XID_PV_TIPO_ADJUNTO { get; set; }
        [DataMember]
        [Display(Name = "Tipo de documento:")]
        public string TIPO_ADJUNTO { get; set; }
        [DataMember]
        public string XID_PV_PREVALIDAR_FILE { get; set; }
        [DataMember]
        public string NOMBRE_REFERENCIAL { get; set; }
        [DataMember]
        public string NOMBRE_FILE { get; set; }
        [DataMember]
        public string RUTA_FILE { get; set; }
        [DataMember]
        [Display(Name = "Estado de la Revisión:")]
        public string XID_PV_ESTADO_PREVALIDACION { get; set; }
        [DataMember]
        public string ESTADO_PREVALIDACION { get; set; }
        [DataMember]
        [Display(Name = "Fecha de derivación:")]
        public string STR_FEC_DERIVACION { get; set; }
        [DataMember]
        public string STR_FEC_RECEPCION { get; set; }
        [DataMember]
        public string STR_FEC_RESPUESTA { get; set; }
        [DataMember]
        [Display(Name = "Certificado Asociado:")]
        public string XID_PV_PREVALIDAR_TIT_HAB { get; set; }
        [DataMember]
        public string XID_PV_PREVALIDAR_OPSPECS { get; set; }
        [DataMember]
        public string XID_PV_PREVALIDAR_AERONAVE { get; set; }
        [DataMember]
        public string XID_PV_PREVALID_AERO_FILE { get; set; }
        [DataMember]
        public string XID_PV_PREVALIDAR_TRIPU { get; set; }
        [DataMember]
        public string XID_PV_PREVALID_TRIPU_FILE { get; set; }
        [DataMember]
        public string ID_SITUACION { get; set; }
        [DataMember]
        public List<T_MAE_PV_ESTADO_PREVALIDACION> l_MAE_PV_ESTADO_PREVALIDACION { get; set; }
        [DataMember]
        public string FLG_TIT_HAB { get; set; }
        [DataMember]
        public string FLG_OPSPECS { get; set; }
        [DataMember]
        public string FLG_AERONAVE { get; set; }
        [DataMember]
        public string FLG_TRIPULACION { get; set; }
        [DataMember]
        public string FLG_ACTUALIZAR_DOCUMENTACION { get; set; }
        [DataMember]
        [Display(Name = "País de Emisión:")]
        public string XID_PAIS_EMISION { get; set; }
        [DataMember]
        [Display(Name = "No. de Certificado:")]
        public string CORRELATIVO { get; set; }
        [DataMember]
        [Display(Name = "Fecha de Emisión:")]
        public string FECHA_EMISION { get; set; }
        [DataMember]
        [Display(Name = "Fecha de Vencimiento:")]
        public string FECHA_VENCIMIENTO { get; set; }
        [DataMember]
        [Display(Name = "Tipo de Operación:")]
        public string TIPO_OPERACION { get; set; }
        [DataMember]
        [Display(Name = "Tipo de Aeronave:")]
        public string TIPO_AERONAVE { get; set; }
        [DataMember]
        [Display(Name = "Matrícula:")]
        public string MATRICULA { get; set; }
        [DataMember]
        [Display(Name = "Área de Operación:")]
        public string AREA_OPERACION { get; set; }
        [DataMember]
        [Display(Name = "Fabricante:")]
        public string XID_FABRICANTE_PA { get; set; }
        [DataMember]
        [Display(Name = "Modelo:")]
        public string XID_MODELO_TIPO_AERONAVE_PA { get; set; }
        [DataMember]
        [Display(Name = "Peso Básico Vacío:")]
        public string PESO_BASICO_VACIO { get; set; }
        [DataMember]
        [Display(Name = "Situación de la Aeronave:")]
        public string XID_SITUACION_AERONAVE{ get; set; }
        [DataMember]
        [Display(Name = "Tipo de Licencia:")]
        public string XID_TIPO_LICENCIA { get; set; }
        [DataMember]
        [Display(Name = "Número de Licencia:")]
        public string NUMERO_LICENCIA { get; set; }
        [DataMember]
        [Display(Name = "Nombre:")]
        public string NOMBRE { get; set; }
        [DataMember]
        [Display(Name = "Apellido Paterno:")]
        public string APELLIDO_PATERNO { get; set; }
        [DataMember]
        [Display(Name = "Apellido Materno:")]
        public string APELLIDO_MATERNO { get; set; }
        [DataMember]
        public List<T_GENM_PAIS> l_GENM_PAIS { get; set; }
        [DataMember]
        public List<T_GENM_PV_PREVALIDAR_TIT_HAB> l_GENM_PV_PREVALIDAR_TIT_HAB { get; set; }
        [DataMember]
        public List<T_GEND_PV_CAT_PREVALI_TIPO_ADJ> l_GEND_PV_CAT_PREVALI_TIPO_ADJ { get; set; }
        [DataMember]
        public List<T_GENM_FABRICANTE_PA> l_T_GENM_FABRICANTE_PA { get; set; }
        [DataMember]
        public List<T_MAE_MODELO_TIPO_AERONAVE_PA> l_T_MAE_MODELO_TIPO_AERONAVE_PA { get; set; }
        [DataMember]
        public List<T_MAE_TIPO_LICENCIA> l_T_MAE_TIPO_LICENCIA { get; set; }
        [DataMember]
        public List<T_MAE_SITUACION_AERONAVE_PA> l_T_MAE_SITUACION_AERONAVE_PA { get; set; }
        [DataMember]
        public XElement xEleAeronave { get; set; }
    }
}
