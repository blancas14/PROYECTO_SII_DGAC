using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_MAPA_PERU
    {
        [DataMember]
        public int ID_MAPA_PERU { get; set; }

        [DataMember]
        public string NOMBRE { get; set; }

        [DataMember]
        public string ABREVIATURA { get; set; }

        [DataMember]
        public int TEXT_X { get; set; }

        [DataMember]
        public int TEXT_Y { get; set; }

        [DataMember]
        public string COLOR { get; set; }

        [DataMember]
        public string HOVECOLOR { get; set; }

        [DataMember]
        public string SELECTEDCOLOR { get; set; }

        [DataMember]
        public string CODIGO { get; set; }

        [DataMember]
        public string NOMBRE_PATH { get; set; }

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
