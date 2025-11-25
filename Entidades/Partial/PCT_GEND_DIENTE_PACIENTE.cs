using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_DIENTE_PACIENTE
    {
        public T_GEND_DIENTE_PACIENTE()
        {
        }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string XID_DIENTE_PACIENTE { get; set; }

        [DataMember]
        public string XID_FICHA_EXAMEN { get; set; }
        

        [DataMember]
        public string XID_EVALUACION_CLINICA { get; set; }

        [DataMember]
        public string XID_DIENTE { get; set; }

        [DataMember]
        public string XID_ESTADO_DIENTE { get; set; }
    }
}
