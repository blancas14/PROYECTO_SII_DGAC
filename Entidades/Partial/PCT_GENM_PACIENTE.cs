using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PACIENTE
    {
        public T_GENM_PACIENTE() { }

        [DataMember]
        public string XID_PACIENTE { get; set; }

        [DataMember]
        public string DES_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        public string XFECHA_NACIMIENTO { get; set; }

        [DataMember]
        public string DESC_COLOR_CABELLO { get; set; }

        [DataMember]
        public string DESC_COLOR_OJOS { get; set; }

        [DataMember]
        public string DESC_TIPO_FISICO { get; set; }

        [DataMember]
        public string DESC_TIPO_GENERO { get; set; }
    }
}
