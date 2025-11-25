using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System;

namespace Entidades
{
    public partial class T_GENM_PV_SOLICITUD_PERMISO
    {
        public T_GENM_PV_SOLICITUD_PERMISO() 
        {
            O_GEND_PV_DATOS_OPERADOR = new T_GEND_PV_DATOS_OPERADOR();
            O_GEND_PV_DATOS_SOLICITANTE = new T_GEND_PV_DATOS_SOLICITANTE();
            O_GEND_PV_DATOS_FACTURACION = new T_GEND_PV_DATOS_FACTURACION();
            O_GEND_PV_INFORMACION_VUELO = new T_GEND_PV_INFORMACION_VUELO();
            O_GEND_PV_AERONAVE = new T_GEND_PV_AERONAVE();
            O_GEND_PV_TRIPULANTE = new T_GEND_PV_TRIPULANTE();
            O_GEND_PV_FILE_SOLICITUD_PERM = new T_GEND_PV_FILE_SOLICITUD_PERM();
            L_GEND_PV_INFORMACION_VUELO = new List<T_GEND_PV_INFORMACION_VUELO>();
            L_GEND_PV_AERONAVE = new List<T_GEND_PV_AERONAVE>();
            L_GEND_PV_TRIPULANTE = new List<T_GEND_PV_TRIPULANTE>();
            L_GENM_PV_DERIVAR_SOLICITUD = new List<T_GENM_PV_DERIVAR_SOLICITUD>();
            L_GEND_PV_FILE_PREVALIDAR_FILE_TIT_HAB = new List<T_GEND_PV_PREVALIDAR_FILE>();
            L_GEND_PV_FILE_PREVALIDAR_FILE_OPSPECS = new List<T_GEND_PV_PREVALIDAR_FILE>();
        }
        [DataMember]
        public string XID_PV_SOLICITUD_PERMISO { get; set; }
        [DataMember]
        public string XCONT_SOLICITUD_PERMISO { get; set; }
        [DataMember]
        public string XID_PV_DATOS_OPERADOR { get; set; }
        [DataMember]
        public string XID_PV_DATOS_SOLICITANTE { get; set; }
        [DataMember]
        public string XID_PV_DATOS_FACTURACION { get; set; }
        [DataMember]
        [Display(Name = "Estado del permiso")]
        public string XID_PV_SITUACION_PERMISO { get; set; }
        [DataMember]
        [Display(Name = "Estado del permiso")]
        public string SITUACION_PERMISO { get; set; }
        [DataMember]
        [Display(Name = "Tipo de ambito")]
        public string XID_PV_TIPO_AMBITO { get; set; }
        [DataMember]
        [Display(Name = "Ambito:")]
        public string TIPO_AMBITO { get; set; }
        [DataMember]
        [Display(Name = "Tipo de Autorización:")]
        public string XID_TIPO_AUTORIZACION { get; set; }
        [DataMember]
        [Display(Name = "Tipo de Autorización:")]
        public string TIPO_AUTORIZACION { get; set; }
        [DataMember]
        [Display(Name = "Tipo de permiso")]
        public string XID_PV_PERMISO_AMBITO { get; set; }
        [DataMember]
        [Display(Name = "Permiso del Ambito")]
        public string PERMISO_AMBITO { get; set; }
        [DataMember]
        [Display(Name = "Motivo de vuelo")]
        public string XID_PV_MOT_VUE_X_PER_AMB { get; set; }
        [DataMember]
        [Display(Name = "Motivo de vuelo:")]
        public string MOT_VUE_X_PER_AMB { get; set; }
        [DataMember]
        public string XID_PV_FILE_SOLICITUD_PERM { get; set; }
        [DataMember]
        public string USUARIO_ARCHIVADO_DGAC { get; set; }
        [DataMember]
        public string STR_FEC_ARCHIVADO_DGAC { get; set; }
        [DataMember]
        public string USUARIO_ARCHIVADO_CORPAC { get; set; }
        [DataMember]
        public string STR_FEC_ARCHIVADO_CORPAC { get; set; }
        [DataMember]
        public string USUARIO_ARCHIVADO_OPERADOR { get; set; }
        [DataMember]
        public string STR_FEC_ARCHIVADO_OPERADOR { get; set; }
        [DataMember]
        public string XID_PASO_PERM_INTERNACI_PV { get; set; } 
        [DataMember]
        public string XID_EMISION_PERMIS_VUELO_PV { get; set; }
        [DataMember]
        public string OUT_FLG_RESULT { get; set; }
        [DataMember]
        public string OUT_MESSAGE { get; set; }
        [DataMember]
        public T_GEND_PV_INFORMACION_VUELO O_GEND_PV_INFORMACION_VUELO { get; set; }
        [DataMember]
        public T_GEND_PV_AERONAVE O_GEND_PV_AERONAVE { get; set; }
        [DataMember]
        public T_GEND_PV_TRIPULANTE O_GEND_PV_TRIPULANTE { get; set; }
        [DataMember]
        public List<T_MAE_PV_SITUACION_PERMISO> l_MAE_PV_SITUACION_PERMISO { get; set; }
        [DataMember]
        public List<T_MAE_TIPO_AUTORIZACION> l_MAE_TIPO_AUTORIZACION { get; set; }
        [DataMember]
        public bool APROBAR_PERMISO { get; set; }
        [DataMember]
        public List<T_MAE_PV_ITEM_EVALUACION> l_MAE_PV_ITEM_EVALUACION { get; set; }
        [DataMember]
        public List<T_GENM_PV_AUTOR_EVALUACION> l_GENM_PV_AUTOR_EVALUACION { get; set; }
        [DataMember]
        public List<T_MAE_PV_AREA_EVALUACION> l_MAE_PV_AREA_EVALUACION { get; set; }
        [DataMember]
        public string FECHA_DERIVACION { get; set; }
        [DataMember]
        [Display(Name = "Área de Evaluación:")]
        public string XID_AREA_EVALUACION_AUT { get; set; }
        [DataMember]
        [Display(Name = "Aspecto a Evaluar:")]
        public string XID_PV_ITEM_EVALUACION { get; set; }
        [DataMember]
        [Display(Name = "Derivado A:")]
        public string XID_PV_AUTOR_EVALUACION { get; set; }
        [DataMember]
        [Display(Name = "Observación:")]
        public string OBSERVACION_DERIVACION { get; set; }
        [DataMember]
        public List<T_MAE_PV_TIPO_AMBITO> l_MAE_PV_TIPO_AMBITO { get; set; }
        [DataMember]
        public List<T_GENM_PV_PERMISO_AMBITO> l_GENM_PV_PERMISO_AMBITO { get; set; }
        [DataMember]
        public List<T_GENM_PV_DERIVAR_SOLICITUD> L_GENM_PV_DERIVAR_SOLICITUD { get; set; }
    }
}