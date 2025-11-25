using System;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_PV_TRIPULANTE : BEPaginacion
    {
        [DataMember]
        public int ID_PV_TRIPULANTE { get; set; }
        [DataMember]
        public int ID_PV_SOLICITUD_PERMISO { get; set; }
        [DataMember]
        public int ID_PV_PREVALIDAR_TRIPU { get; set; }
        [DataMember]
        public int ID_PAIS_EMISION { get; set; }      
        [DataMember]
        public int ID_TIPO_LICENCIA { get; set; }   
        [DataMember]
        [Display(Name = "Número de Licencia")]
        public string NUMERO_LICENCIA { get; set; }
        [DataMember]
        [Display(Name = "Nombre")]
        public string NOMBRE_COMPLETO { get; set; }
        [DataMember]
        [Display(Name = "Vigencia de la Documentación")]
        public string FECHA_VENCIMIENTO { get; set; }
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