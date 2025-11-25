using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_CERTIFICACION
    {
        [DataMember]
        public string XCERTIFICACION { get; set; }
        [DataMember]
        public string XPERSONA_JURIDICA { get; set; }
        [DataMember]
        [Display(Name = "Giro :")]
        [Required(ErrorMessage = "Debe seleccionar el Giro")]
        public string XGIRO { get; set; }
        [DataMember]
        public string XID_SUBCLASIFICA_CERT_GIRO { get; set; }
        [DataMember]
        [Display(Name = "Rap")]
        [Required(ErrorMessage = "Debe seleccionar el Rap")]
        public string XRAP { get; set; }
        [DataMember]
        [Display(Name = "Habilitación")]
        //[Required(ErrorMessage = "Debe seleccionar el Rap")]
        public string XHABILITACION { get; set; }
        [DataMember]
        [Display(Name = "Fase")]
        [Required(ErrorMessage = "Debe seleccionar la Fase")]
        public string XFASE { get; set; }
        [DataMember]
        [Display(Name = "Estado")]
        [Required(ErrorMessage = "Debe seleccionar el Estado")]
        public string XESTADO_CERTIFICACION { get; set; }
        [Display(Name = "Tipo Giro")]
        public string TIPO_GIRO { get; set; }
        [Display(Name = "Estado")]
        public string TIPO_ESTADO_CERT { get; set; }
        [Display(Name = "Rap")]
        public string TIPO_RAP { get; set; }
        [DataMember]
        public List<T_GENM_CONTACTO_CERTIFICACION> ListaContactoCertificacion { get; set; }
        [DataMember]
        public string XTIPO_USUARIO { get; set; }
        [DataMember]
        public int ID_HABILITACION { get; set; }
        [DataMember]
        public string RUC { get; set; }
        [DataMember]
        public string CONTACTO { get; set; }
        [DataMember]
        public string TIP_DOCU { get; set; }
        [DataMember]
        public string DNI { get; set; }
        [DataMember]
        public string CARGO { get; set; }
        [DataMember]
        public string XFECHA_INICIAL { get; set; }
        [DataMember]
        public string XFECHA_CERTIFICADO { get; set; }
        [DataMember]
        public string XFECHA_CADUCIDAD { get; set; }
        [DataMember]
        public string STR_FECHA_INICIAL { get; set; }
        [DataMember]
        public string STR_FECHA_CERTIFICADO { get; set; }
        [DataMember]
        public string STR_FECHA_CADUCIDAD { get; set; }
        [DataMember]
        public string XID_FASE_CERTIFICACION { get; set; }
        [DataMember]
        public List<T_MAE_FASE_CERTIFICACION> l_GENM_FASE_CERTIFICACION { get; set; }
        [DataMember]
        public bool FLG_RESOLUCION { get; set; }
        [DataMember]
        public string XID_RESOLUCION_CERTIF { get; set; }
        [DataMember]
        public string OBS_ACTUALIZACION { get; set; }
        [DataMember]
        public string XID_TIPO_ACTIVIDAD_CERTIFICA { get; set; }
        [DataMember]
        public bool FLG_MODIFICA_HABILITACION { get; set; }
        [DataMember]
        [Display(Name = "TUPA:")]
        public string XID_TUPA { get; set; }
        [DataMember]
        public string DESC_GIRO { get; set; }
        [DataMember]
        public string DESC_SUBGIRO { get; set; }
        [DataMember]
        public string NOM_FILE_PERMISO_OPERACION { get; set; }
        [DataMember]
        public string DESC_ADJUNTO_PERMISO_OPERACION { get; set; }
        [DataMember]
        public bool FLG_ACTIVO_PO { get; set; }
        [DataMember]
        public string NOM_FILE_LISTA_CAPACIDADES { get; set; }
        [DataMember]
        public string DESC_ADJUNTO_LISTA_CAPACIDADES { get; set; }
        [DataMember]
        public bool FLG_ACTIVO_LC { get; set; }
        [DataMember]
        public string NOM_FILE_AUTORIZACION_FUNC { get; set; }
        [DataMember]
        public string DESC_ADJUNTO_AUTORIZACION_FUNC { get; set; }
        [DataMember]
        public bool FLG_ACTIVO_AF { get; set; }
        [DataMember]
        public string NOM_FILE_ESPECIF_INSTRUC { get; set; }
        [DataMember]
        public string DESC_ADJUNTO_ESPECIF_INSTRUC { get; set; }
        [DataMember]
        public bool FLG_ACTIVO_EI { get; set; }
        [DataMember]
        public string NOM_FILE_ESPECIF_OPERACION { get; set; }
        [DataMember]
        public string DESC_ADJUNTO_ESPECIF_OPERACION { get; set; }
        [DataMember]
        public bool FLG_ACTIVO_EO { get; set; }
        [DataMember]
        public string NOM_FILE_ESPECIF_ENTRENA { get; set; }
        [DataMember]
        public string DESC_ADJUNTO_ESPECIF_ENTRENA { get; set; }
        [DataMember]
        public bool FLG_ACTIVO_EE { get; set; }
        [DataMember]
        public string NOM_FILE_APROBACION_ESPECI { get; set; }
        [DataMember]
        public string DESC_ADJUNTO_APROBACION_ESPECI { get; set; }
        [DataMember]
        public bool FLG_ACTIVO_AE { get; set; }
        [DataMember]
        public string NOM_FILE_RPT_CIERRE_CERTIF { get; set; }
        [DataMember]
        public string DESC_ADJUNTO_RPT_CIERRE_CERTIF { get; set; }
        [DataMember]
        public bool FLG_ACTIVO_RCC { get; set; }
    }
}
