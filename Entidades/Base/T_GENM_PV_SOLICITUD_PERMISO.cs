using System;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_PV_SOLICITUD_PERMISO : BEPaginacion
    {
        [DataMember]
        public int ID_PV_SOLICITUD_PERMISO { get; set; }
        [DataMember]
        [Display(Name = "Expediente:")]
        public string EXPEDIENTE_TUPA { get; set; }
        [DataMember]
        [Display(Name = "Formulario llenado:")]
        public string CODIGO_FORMULARIO { get; set; }      
        [DataMember]
        public int CONT_SOLICITUD_PERMISO { get; set; }
        [DataMember]
        public int ID_PV_DATOS_OPERADOR { get; set; }
        [DataMember]
        public int ID_PV_DATOS_SOLICITANTE { get; set; }
        [DataMember]
        public int ID_PV_DATOS_FACTURACION { get; set; }
        [DataMember]
        [Display(Name = "Fecha del Trámite:")]
        public string FECHA_SOLICITUD { get; set; }
        [DataMember]
        [Display(Name = "Fecha de Inicio:")]
        public string FECHA_PERMISO_INICIO { get; set; }
        [DataMember]
        [Display(Name = "Fecha de Fin:")]
        public string FECHA_PERMISO_FIN { get; set; }
        [DataMember]
        [Display(Name = "Días de Operación:")]
        public int CANT_DIAS_OPERACION { get; set; }
        [DataMember]
        [Display(Name = "Activo")]
        public bool FLG_ACTIVO { get; set; }
        [DataMember]
        public int ID_PV_SITUACION_PERMISO { get; set; }
        [DataMember]
        public int ID_PV_TIPO_AMBITO { get; set; }
        [DataMember]
        public int ID_TIPO_AUTORIZACION { get; set; }
        [DataMember]
        public int ID_PV_PERMISO_AMBITO { get; set; }
        [DataMember]
        public int ID_PV_MOT_VUE_X_PER_AMB { get; set; }
        [DataMember]
        [Display(Name = "Motivo de vuelo")]
        public string NRO_PASAJEROS { get; set; }
        [DataMember]
        [Display(Name = "Adelanto / Demora")]
        public string ADELANTO_DEMORA { get; set; }
        [DataMember]
        public bool FLG_FLOTA_AUTORIZADA { get; set; }
        [DataMember]
        public bool FLG_TRIPULACION_CALIFICADA { get; set; }
        [DataMember]
        [Display(Name = "Comentarios del Solicitante:")]
        public string COMENTARIOS { get; set; }
        [DataMember]
        public bool FLG_ACTUALIZACION { get; set; }
        [DataMember]
        public bool FLG_MAS_RECIENTE { get; set; }
        [DataMember]
        [Display(Name = "Número de permiso de vuelo asociado")]
        public string NRO_PERMISO_VUELO_ASOCIADO { get; set; }
        [DataMember]
        public int ID_PV_FILE_SOLICITUD_PERM { get; set; }
        [DataMember]
        public bool FLG_DERIVABLE { get; set; }
        [DataMember]
        public bool FLG_DERIVADO { get; set; }
        [DataMember]
        public bool FLG_REVISADO { get; set; }
        [DataMember]
        [Display(Name = "Observaciones por parte de la DGAC")]
        public string OBSERVACIONES_DGAC { get; set; }
        [DataMember]
        public bool FLG_ARCHIVADO_DGAC { get; set; }
        [DataMember]
        public int ID_USUARIO_ARCHIVADO_DGAC { get; set; }
        [DataMember]
        public DateTime FEC_ARCHIVADO_DGAC { get; set; }
        [DataMember]
        public bool FLG_ARCHIVADO_CORPAC { get; set; }
        [DataMember]
        public int ID_USUARIO_ARCHIVADO_CORPAC { get; set; }
        [DataMember]
        public DateTime FEC_ARCHIVADO_CORPAC { get; set; }
        [DataMember]
        public bool FLG_ARCHIVADO_OPERADOR { get; set; }
        [DataMember]
        public int ID_USUARIO_ARCHIVADO_OPERADOR { get; set; }
        [DataMember]
        public DateTime FEC_ARCHIVADO_OPERADOR { get; set; }
        [DataMember]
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
        public T_GEND_PV_DATOS_OPERADOR O_GEND_PV_DATOS_OPERADOR { get; set; }
        [DataMember]
        public T_GEND_PV_DATOS_SOLICITANTE O_GEND_PV_DATOS_SOLICITANTE { get; set; }
        [DataMember]
        public T_GEND_PV_DATOS_FACTURACION O_GEND_PV_DATOS_FACTURACION { get; set; }
        [DataMember]
        public List<T_GEND_PV_INFORMACION_VUELO> L_GEND_PV_INFORMACION_VUELO { get; set; }
        [DataMember]
        public List<T_GEND_PV_AERONAVE> L_GEND_PV_AERONAVE { get; set; }
        [DataMember]
        public List<T_GEND_PV_TRIPULANTE> L_GEND_PV_TRIPULANTE { get; set; }
        [DataMember]
        public T_GEND_PV_FILE_SOLICITUD_PERM O_GEND_PV_FILE_SOLICITUD_PERM { get; set; }
        [DataMember]
        public List<T_GEND_PV_PREVALIDAR_FILE> L_GEND_PV_FILE_PREVALIDAR_FILE_TIT_HAB { get; set; }
        [DataMember]
        public List<T_GEND_PV_PREVALIDAR_FILE> L_GEND_PV_FILE_PREVALIDAR_FILE_OPSPECS { get; set; }
    }
}