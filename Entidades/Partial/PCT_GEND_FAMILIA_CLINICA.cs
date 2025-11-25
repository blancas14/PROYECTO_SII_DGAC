using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_FAMILIA_CLINICA
    {
        public T_GEND_FAMILIA_CLINICA()
        {
        }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string XID_FAMILIA_CLINICA { get; set; }

        [DataMember]
        public string XID_PARENTESCO { get; set; }
        

        [DataMember]
        public string XID_ADVERBIO { get; set; }

        [DataMember]
        public string XID_FICHA_EXAMEN { get; set; }

        [DataMember]
        public string XID_ESTADO_PACIENTE { get; set; }

        [DataMember]
        public string XASMA_ALERGIA { get; set; }

        [DataMember]
        public string XCANCER { get; set; }

        [DataMember]
        public string XDIABETES { get; set; }

        [DataMember]
        public string XCARDIACA { get; set; }

        [DataMember]
        public string XDIGESTIVA { get; set; }

        [DataMember]
        public string XRENAL { get; set; }
        

    }
}
