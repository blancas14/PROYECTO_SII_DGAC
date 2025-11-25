using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{

    public partial class T_GENM_TRABAJADOR_CONOCIMIENTO
    {
        public T_GENM_TRABAJADOR_CONOCIMIENTO() { }

        [DataMember]
        public string XID_TRABAJADOR_CONOCIMIENTO { get; set; }
        [DataMember]
        public string XID_TIPO_CONOCIMIENTO { get; set; }
        [DataMember]
        public string XID_HTRABAJADOR { get; set; }
        [DataMember]
        public string XID_TRABAJADOR { get; set; }
        [DataMember]
        public string XID_TITULO_PROFESIONAL { get; set; }
        [DataMember]
        public string XID_TIPO_MODALIDAD { get; set; }
        [DataMember]
        public string XID_TIPO_PARTICIPACION { get; set; }
        [DataMember]
        public string GRADO_INSTRUCCION { get; set; }
        [DataMember]
        public string NOMBRE_ARCHIVO { get; set; }
        [DataMember]
        public string NOMBRE_FILE { get; set; }
        [DataMember]
        public string DESC_GRADO_INSTRUCCION { get; set; }
        [DataMember]
        public string DESC_TITULO_PROFESIONAL { get; set; }
        [DataMember]
        public string DESC_TIPO_MODALIDAD { get; set; }
        [DataMember]
        public string DESC_TIPO_PARTICIPACION { get; set; }
        [DataMember]
        public Int32 ID_TRABAJADOR_FILE_CONOCIMIENT { get; set; }
        [DataMember]
        public string XID_TRABAJADOR_FILE_CONOCIMIENT { get; set; }
    }
}
