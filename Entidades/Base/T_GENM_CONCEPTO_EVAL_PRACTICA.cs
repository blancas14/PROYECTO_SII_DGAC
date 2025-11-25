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
    public partial class T_GENM_CONCEPTO_EVAL_PRACTICA
    {
        [DataMember]
        public int ID_CONCEPTO_EVAL_PRACTICA { get; set; }

        [DataMember]
        public int ID_TRAMITE_EVAL_PRACTICA { get; set; }

        [DataMember]
        public int ID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string DESCRIPCION_LICENCIA { get; set; }

        [DataMember]
        public string DESCRIPCION_TRAMITE { get; set; }

        [DataMember]
        public bool FLG_PAGO_TUPA { get; set; }

        [DataMember]
        public string AuthKey { get; set; }
    }
}
