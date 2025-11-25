using System;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_MAE_PV_ESTADO_PREVALIDACION : BEPaginacion
    {
        [DataMember]
        public int ID_PV_ESTADO_PREVALIDACION { get; set; }    
        [DataMember]
        [Display(Name = "Estado:")]
        public string DESCRIPCION_ESP { get; set; }
        [DataMember]
        [Display(Name = "Estado:")]
        public string DESCRIPCION_ENG { get; set; }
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
