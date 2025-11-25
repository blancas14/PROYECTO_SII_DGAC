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
    public partial class T_GEND_FDP_FINAL : BEPaginacion
    {
        [DataMember]
        public int ID_FDP_FINAL { get; set; }

        [DataMember]
        public int ID_DATOS_FDP { get; set; }
        
        [DataMember]
        public string SECTOR_TRANSFER { get; set; }

        [DataMember]
        public string FECHA_TRANSFER { get; set; }

        [DataMember]
        public string NUMERO_HORA { get; set; }

        [DataMember]
        [Display(Name = "Activo?")]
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
