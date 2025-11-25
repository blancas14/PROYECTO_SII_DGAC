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
    public partial class T_GENM_CERTIFICACION : BEPaginacion
    {
        [DataMember]
        public int ID_CERTIFICACION { get; set; }
        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        public int ID_GIRO  { get; set; }
        [DataMember]
        public string ID_SUBCLASIFICA_CERT_GIRO { get; set; }
        [DataMember]
        public int ID_SUBCLASIFICACION_CERT { get; set; }
        [DataMember]
        public string MATRICULA_AERONAVE { get; set; }
        [DataMember]
        public int ID_RAP { get; set; }
        [DataMember]
        [Display(Name = "Fase")]
        public string FASE { get; set; }
        [DataMember]
        public int ID_ESTADO_AUTO_CERT { get; set; }
        [DataMember]
        [Display(Name = "Resolución Directorial")]
        [MaxLength(500, ErrorMessage = "La Resolución Directorial no debe exceder 500 caracteres")]
        //[Required(ErrorMessage = "Debe Ingresar la Resolución Directorial")]
        public string RESOLUCION_DIRECTORIAL { get; set; }
        [DataMember]
        [Display(Name = "Nro. Certificado")]
        [MaxLength(500, ErrorMessage = "El Nro. de Certificado no debe exceder 500 caracteres")]
        public string NRO_CERTIFICADO{ get; set; }
        [DataMember]
        [Display(Name = "OPSPECS")]
        public bool FLG_OPSPECS { get; set; }
        [DataMember]
        [Display(Name = "Dirección")]
        [MaxLength(500, ErrorMessage = "La Direccion no debe exceder 500 caracteres")]
        //[Required(ErrorMessage = "Debe Ingresar la Direccion")]
        public string DIRECCION_CERTIFICACION { get; set; }
        [DataMember]
        [Display(Name = "Fecha Inicio")]
        [Required(ErrorMessage = "Debe Ingresar la Fecha Inicio")]
        public DateTime FECHA_INICIAL{ get; set; }
        [DataMember]
        [Display(Name = "Fecha Certificado")]
        //[Required(ErrorMessage = "Debe Ingresar la Fecha de Certificado")]
        public DateTime? FECHA_CERTIFICADO { get; set; }
        [DataMember]
        [Display(Name = "Fecha Caducidad")]
        //[Required(ErrorMessage = "Debe Ingresar la Fecha de Certificado")]
        public DateTime? FECHA_CADUCIDAD { get; set; }
        [DataMember]
        [Display(Name = "Nombre Base")]
        [MaxLength(500, ErrorMessage = "El Nombre Base no debe exceder 500 caracteres")]
        //[Required(ErrorMessage = "Debe Ingresar la Nombre Base")]
        public string NOMBRE_BASE_PRINCIPAL { get; set; }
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
        public bool FLG_FLAG_RD { get; set; }

        [DataMember]
        public string NOMBRE_FILE_RD { get; set; }

        [DataMember]
        public string DESC_FILE_RD { get; set; }
    }
}
