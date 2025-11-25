using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    [Serializable]
    public partial class T_MAE_CARGO_DGAC : BEPaginacion
    {
        [DataMember]
        public int ID_CARGO_DGAC { get; set; }

        [DataMember]
        public int ID_TIPO_CARGO_DGAC { get; set; }

        [DataMember]
        [Display(Name="Cargo")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [Display(Name = "Estado")]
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
