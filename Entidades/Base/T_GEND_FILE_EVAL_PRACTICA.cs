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
    public partial class T_GEND_FILE_EVAL_PRACTICA
    {
        [DataMember]
        public int ID_FILE_EVAL_PRACTICA { get; set; }

        [DataMember]
        public int ID_EVAL_PRACTICA_ONLINE { get; set; }

        [DataMember]
        public string DESC_FILE { get; set; }

        [DataMember]
        public string NOMBRE_ARCHIVO { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }
    }
}
