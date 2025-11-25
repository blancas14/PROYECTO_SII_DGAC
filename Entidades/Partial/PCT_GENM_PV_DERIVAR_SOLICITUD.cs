using Entidades.Helpers;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Xml.Linq;

namespace Entidades
{
    public partial class T_GENM_PV_DERIVAR_SOLICITUD
    {
        public T_GENM_PV_DERIVAR_SOLICITUD() { }
        [DataMember]
        [Encryption("ID_PV_DERIVAR_SOLICITUD")]
        public string XID_PV_DERIVAR_SOLICITUD { get; set; }
        [DataMember]
        //[Encryption("ID_TIPO_AMBITO")]
        public string XID_PV_TIPO_AMBITO { get; set; }
        [DataMember]
        [Encryption("ID_PV_SOLICITUD_PERMISO")]
        public string XID_PV_SOLICITUD_PERMISO { get; set; }
        [DataMember]
        [Encryption("ID_PERSONA_JURIDICA")]
        public string XID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        [Display(Name = "Operador:")]
        public string NOMBRE_RAZON_SOCIAL { get; set; }
        [DataMember]
        [Encryption("ID_USUARIO_SOLICITANTE")]
        public string XID_USUARIO_SOLICITANTE { get; set; }
        [DataMember]
        public string USUARIO_SOLICITANTE { get; set; }
        [DataMember]
        [Encryption("ID_USUARIO_ORIGEN")]
        public string XID_USUARIO_ORIGEN { get; set; }
        [DataMember]
        public string USUARIO_ORIGEN { get; set; }       
        [DataMember]
        [Display(Name = "Área de Evaluación:")]
        [Encryption("ID_PV_AREA_EVALUACION")]
        public string XID_PV_AREA_EVALUACION { get; set; }
        [DataMember]
        [Display(Name = "Área de Evaluación:")]
        public string AREA_EVALUACION { get; set; }
        [DataMember]
        [Display(Name = "Aspecto a Evaluar:")]
        [Encryption("ID_PV_ITEM_EVALUACION")]
        public string XID_PV_ITEM_EVALUACION { get; set; }
        [DataMember]
        [Display(Name = "Aspecto a Evaluar:")]
        public string ITEM_EVALUACION { get; set; }
        [DataMember]
        [Encryption("ID_USUARIO_DESTINO")]
        public string XID_USUARIO_DESTINO { get; set; }
        [DataMember]
        public string USUARIO_DESTINO { get; set; }
        [DataMember]
        [Display(Name = "Estado de la Revisión:")]
        [Encryption("ID_PV_ESTADO_DERIVACION")]
        public string XID_PV_ESTADO_DERIVACION { get; set; }
        [DataMember]
        [Encryption("ID_PV_FILE_RPTA_DERIVACION")]
        public string XID_PV_FILE_RPTA_DERIVACION{ get; set; }
        [DataMember]
        public string NOMBRE_REFERENCIAL { get; set; }
        [DataMember]
        public string NOMBRE_FILE { get; set; }
        [DataMember]
        public string RUTA_FILE { get; set; }
        [DataMember]
        public string ESTADO_DERIVACION { get; set; }
        [DataMember]
        [Display(Name = "Fecha de derivación:")]
        public string STR_FEC_DERIVACION { get; set; }
        [DataMember]
        public string STR_FEC_RECEPCION { get; set; }
        [DataMember]
        public string STR_FEC_RESPUESTA { get; set; }
        [DataMember]
        public string ID_SITUACION { get; set; }
        [DataMember]
        public List<T_MAE_PV_ESTADO_DERIVACION> l_MAE_PV_ESTADO_DERIVACION { get; set; }
    }
}
