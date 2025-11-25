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
    public partial class T_GEND_TRANSFER_FDP
    {
        [DataMember]
        public int ID_TRANSFER_FDP { get; set; }

        [DataMember]
        public int ID_FDP { get; set; }

        [DataMember]
        public string CODIGO { get; set; }

        [DataMember]
        public string SECTOR_TRANSFER { get; set; }

        [DataMember]
        public string SECTOR_TRANSFER_I { get; set; }
        

        [DataMember]
        public string HORA { get; set; }

        [DataMember]
        public string FECHA { get; set; }

        [DataMember]
        public DateTime FECHA_HORA { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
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
