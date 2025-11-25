using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public class BETramitePVN : BEPaginacion
    {
        [DataMember]
        public string XID_PV_SOLICITUD_PERMISO { get; set; }
        [DataMember]
        public bool FLG_RUC { get; set; }
        [DataMember]
        [Display(Name = "RUC :")]
        public string RUC { get; set; }
        [DataMember]
        [Display(Name = "Operador :")]
        public string RAZON_SOCIAL { get; set; }
        [DataMember]
        [Display(Name = "Fecha del Trámite :")]
        public string STR_FEC_TRAMITE { get; set; }
        [DataMember]
        [Display(Name="Expediente :")]
        public string STR_EXPEDIENTE_TUPA { get; set; }
        [DataMember]
        public int ID_TIPO_AMBITO { get; set; }
        [DataMember]
        [Display(Name = "Ambito :")]
        public string DESC_AMBITO { get; set; }
        [DataMember]
        [Display(Name = "Autorización :")]
        public string DESC_AUTORIZACION { get; set; }
        [DataMember]
        [Display(Name = "Actividad :")]
        public string DESC_ACTIVIDAD { get; set; }
        [DataMember]
        public bool FLG_ESTADO { get; set; }
        [DataMember]
        public string XID_DERIVACION_PERMISO_AUT { get; set; }
        [DataMember]
        public bool FLG_DERIVABLE { get; set; }
        [DataMember]
        public bool FLG_DERIVADO { get; set; }
        [DataMember]
        public bool FLG_REVISADO { get; set; }
        [DataMember]
        public Int32 PASO_PERMISO { get; set; }
        [DataMember]
        public string XID_PV_SITUACION_PERMISO { get; set; }
        [DataMember]
        public string DESC_SITUACION_ESP { get; set; }
        [DataMember]
        public string DESC_SITUACION_ENG { get; set; }
        [DataMember]
        public string COLOR { get; set; }
        [DataMember]
        public string XCONT_SOLICITUD_PERMISO { get; set; }
        [DataMember]
        public string STR_FECHA_DERIVA { get; set; }
        [DataMember]
        public string STR_OBS_DERIVA { get; set; }
        [DataMember]
        public string XID_PASO_PERMISO_AUT { get; set; }
        [DataMember]
        [Display(Name="Situación")]
        public int ID_SITUACION_PERMISO_AUT { get; set; }
        [DataMember]
        public string DESC_NUM_PERMISO { get; set; }
        [DataMember]
        public string FULL_NAME_SOLICITANTE { get; set; }
        [DataMember]
        public int ID_OPERADOR_PERMISO_AUT { get; set; }
        [DataMember]
        public string RAZON_SOCIAL_OPERADOR { get; set; }
        [DataMember]
        public string XID_PV_EMISION_PERMIS_VUELO { get; set; }
        [DataMember]
        public string NUM_ACTUALIZACION { get; set; }
        [DataMember]
        [Display(Name = "Fecha de Emisión del PV:")]
        public string STR_FEC_EMISION { get; set; }
        [DataMember]
        public bool FLG_ARCHIVADO_DGAC { get; set; }
        [DataMember]
        public bool FLG_ARCHIVADO_OPERADOR { get; set; }
        [DataMember]
        public bool FLG_ARCHIVADO_CORPAC { get; set; }
    }
}
