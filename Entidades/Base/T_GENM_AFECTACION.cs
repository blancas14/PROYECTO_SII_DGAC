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
    public partial class T_GENM_AFECTACION
    {
        [DataMember]
        public int ID_AFECTACION { get; set; }

        [DataMember]
        public int ID_SUCESO_NO { get; set; }

        [DataMember]
        [Display(Name = "Parte Aeronave")]
        public int ID_PARTE_AERONAVE { get; set; }

        [DataMember]
        public string DESC_PARTE_AERONAVE { get; set; }

        [DataMember]
        public bool FLG_TRIP_NOTIFICADA { get; set; }

        [DataMember]
        [Display(Name = "Activo?")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public string DESC_OTRO { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public List<T_MAE_CONSECUENCIA_VUELO> T_MAE_CONSECUENCIA_VUELO { get; set; }

        [DataMember]
        public List<T_MAE_PARTE_AERONAVE> T_MAE_PARTE_AERONAVE { get; set; }

        [DataMember]
        public string DESC_OTRA_PARTE { get; set; }
    }
}
