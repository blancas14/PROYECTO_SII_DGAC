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
    public partial class T_GENM_AUTORIZACION :BEPaginacion
    {
        [DataMember]
        public int ID_PERSONA_JURIDICA{ get; set; }
        [DataMember]
        public int ID_TIPO_AUTORIZACION{ get; set; }
        [DataMember]
        public int ID_ESTADO_AUTO_CERT { get; set; }
        [DataMember]
        [Display(Name = "Resolución Directorial")]
        [MaxLength(500, ErrorMessage = "La Resolución Directorial no debe exceder 500 caracteres")]
        //[Required(ErrorMessage = "Debe Ingresar la Resolución Directorial")]
        public string RESOLUCION_DIRECTORIAL { get; set; }
        [DataMember]
        [Display(Name = "Fecha Inicio")]
        [Required(ErrorMessage = "Debe Ingresar la Fecha Inicio")]
        public DateTime? FECHA_INICIO { get; set; }
        [DataMember]
        [Display(Name = "Fecha Caducidad")]
        [Required(ErrorMessage = "Debe Ingresar la Fecha Caducidad")]
        public DateTime? FECHA_CADUCIDAD{ get; set; }
        [DataMember]
        [Display(Name = "Nombre Base")]
        //[MaxLength(500, ErrorMessage = "El Nombre Base no debe exceder 500 caracteres")]
        //[Required(ErrorMessage = "Debe Ingresar la Nombre Base")]
        public string NOMBRE_BASE_PRINCIPAL{ get; set; }
        [DataMember]
        [Display(Name = "Direccion")]
        //[MaxLength(500, ErrorMessage = "La Direccion no debe exceder 500 caracteres")]
        //[Required(ErrorMessage = "Debe Ingresar la Direccion")]
        public string DIRECCION_AUTORIZACION{ get; set; }
        [DataMember]
        [Display(Name = "Fecha Resolución")]
        public DateTime FECHA_RESOLUCION { get; set; }
        [DataMember]
        [Display(Name = "Publicación El Peruano")]
        public DateTime FECHA_PUBLICACION_PERUANO { get; set; }
        [DataMember]
        [Display(Name = " Número PVI / PVN")]
        public string NUMERO_PVI { get; set; }
        [DataMember]
        [Display(Name = "Modificatoria?")]
        public bool FLG_AMPLIACION { get; set; }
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

        [Display(Name = "Modificación")]
        public bool FLG_MODIFICACION { get; set; }

        [Display(Name = "Motivo de Moficación")]
        public string TXA_MODIFICACION { get; set; }

        public int ID_TIPO_AUTORIZACION_ORIGEN { get; set; }
    }
}
