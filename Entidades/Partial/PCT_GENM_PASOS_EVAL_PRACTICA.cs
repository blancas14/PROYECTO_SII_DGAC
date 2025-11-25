using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PASOS_EVAL_PRACTICA
    {
        public T_GENM_PASOS_EVAL_PRACTICA() { }

        [DataMember]
        public string XID_PASOS_EVAL_PRACTICA { get; set; }

        [DataMember]
        public string XID_EVAL_PRACTICA_ONLINE { get; set; }

        [DataMember]
        public string XID_SITUACION_EVAL_PRACTICA { get; set; }

        [DataMember]
        public string DESC_SITUACION { get; set; }

        [DataMember]
        public string NOMBRE_SOLICITANTE { get; set; }

        [DataMember]
        public string DESC_LICENCIA { get; set; }

        [DataMember]
        public string DESC_TRAMITE { get; set; }

        [DataMember]
        public string DESC_AREA { get; set; }

        [DataMember]
        public bool FLG_PROGRAMADO { get; set; }

        [DataMember]
        public bool FLG_INSPECCIONADO { get; set; }

    }
}
