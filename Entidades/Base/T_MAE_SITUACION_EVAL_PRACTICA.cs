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
    public partial class T_MAE_SITUACION_EVAL_PRACTICA : BEPaginacion
    {
        [DataMember]
        public int ID_SITUACION_EVAL_PRACTICA { get; set; }

        [DataMember]
        public int ORDEN { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string COLOR { get; set; }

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
