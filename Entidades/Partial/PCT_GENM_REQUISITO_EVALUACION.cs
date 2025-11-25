using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_REQUISITO_EVALUACION
    {
        public T_GENM_REQUISITO_EVALUACION() { }

        [DataMember]
        public string XID_REQUISITO_EVALUACION { get; set; }

        [DataMember]
        public string XID_EVAL_PRACTICA_ONLINE { get; set; }

        [DataMember]
        public string XID_RES_EVAL_EXAMEN { get; set; }

        [DataMember]
        public string XID_TRAMITE_EVAL_PRACTICA { get; set; }

        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        public string NUMERO_LICENCIA { get; set; }

        [DataMember]
        public string REQUISITO { get; set; }

        [DataMember]
        public string RESULTADO { get; set; }

        [DataMember]
        public string XFEC_VENCIMIENTO { get; set; }

        [DataMember]
        public int ID_TIPO_TRAMITE_ANTERIOR { get; set; }
        
        [DataMember]
        public bool FLAG_RESULT_TRAMITE { get; set; }

        [DataMember]
        public string XID_PERSONAL_AERONAUTICO { get; set; }

    }
}
