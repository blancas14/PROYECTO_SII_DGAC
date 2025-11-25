using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_MAE_PV_MOTIVO_VUELO : BEPaginacion
    {
        [DataMember]
        public int ID_PV_MOTIVO_VUELO { get; set; }
        [DataMember]
        [Display(Name="Descripción en español")]
        public string DESC_ESP_MOTIVO { get; set; }
        [DataMember]
        [Display(Name = "Descripción en ingles")]
        public string DESC_ENG_MOTIVO { get; set; }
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
