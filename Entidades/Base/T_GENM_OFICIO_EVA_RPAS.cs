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
    public partial class T_GENM_OFICIO_EVA_RPAS
    {
        [DataMember]
        public int ID_OFICIO_EVA_RPAS { get; set; }
        [DataMember]
        public int ID_INFORME_LISTA_EVA_RPAS { get; set; }
        [DataMember]
        public string DESC_OFICIO { get; set; }
        [DataMember]
        public string NRO_RPAS { get; set; }
        [DataMember]
        public string DESC_FILE_OFICIO { get; set; }
        [DataMember]
        public int ID_COORDINADOR { get; set; }
        [DataMember]
        public DateTime FEC_EMISION { get; set; }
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
