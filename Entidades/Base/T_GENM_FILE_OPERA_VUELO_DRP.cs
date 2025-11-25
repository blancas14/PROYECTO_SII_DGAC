using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GENM_FILE_OPERA_VUELO_DRP
    {
        [DataMember]
        public int ID_FILE_OPERACION { get; set; }
        [DataMember]
        public int ID_FORMATO_OPERACION { get; set; }
        [DataMember]
        public string NOM_FILE { get; set; }
        [DataMember]
        public string DESC_FILE { get; set; }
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

        [DataMember]
        public string LOGIN { get; set; }
        [DataMember]
        public string STR_FEC_REG { get; set; }
        [DataMember]
        public int NRO_REG { get; set; }
    }
}
