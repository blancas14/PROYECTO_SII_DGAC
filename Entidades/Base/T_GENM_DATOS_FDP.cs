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
    public partial class T_GENM_DATOS_FDP : BEPaginacion
    {
        [DataMember]
        public int ID_DATOS_FDP { get; set; }

        [DataMember]
        public int ID_FDP { get; set; }

        [DataMember]
        public string CODIGO { get; set; }

        [DataMember]
        public string FECHA_RECEIVED { get; set; }

        [DataMember]
        public string HORA_RECEIVED { get; set; }

        [DataMember]
        public string FECHA_ASSUME { get; set; }

        [DataMember]
        public string HORA_ASSUME { get; set; }

        [DataMember]
        public string RECIEVED { get; set; }

        [DataMember]
        public string ASSUME { get; set; }

        [DataMember]
        public string SECTOR { get; set; }


        [DataMember]
        public List<T_GEND_TRANSFER_FDP> l_T_GEND_TRANSFER_FDP { get; set; }

        [DataMember]
        public List<T_GEND_FDP_FINAL> l_T_GEND_FDP_FINAL { get; set; }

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
