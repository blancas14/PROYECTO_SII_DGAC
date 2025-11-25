using System;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_PV_DATOS_FACTURACION : BEPaginacion
    {
        [DataMember]
        public int ID_PV_DATOS_FACTURACION { get; set; }
        [DataMember]
        public int ID_SOL_PERMIS_INTERNACI_PV { get; set; }
        [DataMember]
        [Display(Name = "Nombre / Razón Social")]
        public string NOMBRE_RAZON_SOCIAL { get; set; }
        [DataMember]
        [Display(Name = "Domicilio")]
        public string DOMICILIO { get; set; }
        [DataMember]
        [Display(Name = "Teléfono")]
        public string TELEFONO { get; set; }
        [DataMember]
        [Display(Name = "Email")]
        public string EMAIL { get; set; }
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
    }
}