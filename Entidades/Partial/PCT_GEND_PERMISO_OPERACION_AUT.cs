using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_PERMISO_OPERACION_AUT
    {
        public T_GEND_PERMISO_OPERACION_AUT() { }

        [DataMember]
        public string XID_PERMISO_OPERACION { get; set; }

        [DataMember]
        public string XID_DEPARTAMENTO { get; set; }

        [DataMember]
        public string XID_PROVINCIA { get; set; }

        [DataMember]
        public string XID_DISTRITO { get; set; }

        [DataMember]
        public string XID_TIPO_AERODROMO { get; set; }

        [DataMember]
        public string XID_AERODROMO { get; set; }

        [DataMember]
        public string XID_SUPERFICIE_AUT { get; set; }

        [DataMember]
        public string XID_OBSTRUCCION_AUT { get; set; }

        [DataMember]
        public string DESC_DEPARTAMENTO { get; set; }

        [DataMember]
        public string DESC_PROVINCIA { get; set; }

        [DataMember]
        public string DESC_DISTRITO { get; set; }

        [DataMember]
        public string DESC_AERODROMO { get; set; }

        [DataMember]
        public string XMATRICULAS { get; set; }

        [DataMember]
        public string F_XOBSTRUCCIONES { get; set; }

        [DataMember]
        public string F_XSUPERFICIE { get; set; }

        [DataMember]
        public string F_XLATITUD { get; set; }

        [DataMember]
        public string F_XLONGITUD { get; set; }

        [DataMember]
        public string DESC_SUPERFICIE { get; set; }

        [DataMember]
        public string DESC_OBSTRUCCION { get; set; }

        [DataMember]
        public string DESC_MATRICULAS { get; set; }
        
    }
}
