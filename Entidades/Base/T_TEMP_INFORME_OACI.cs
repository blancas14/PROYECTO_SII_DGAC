using System;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_TEMP_INFORME_OACI
    {
        [DataMember]
        public int ID_TRABAJADOR { get; set; }

        [DataMember] 
        public string DESC_DIRECCION_MTC { get; set; }

        [DataMember] 
        public string DESC_COORDINACION { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        public int ENERO { get; set; }

        [DataMember]
        public int FEBRERO { get; set; }

        [DataMember]
        public int MARZO { get; set; }

        [DataMember]
        public int ABRIL { get; set; }

        [DataMember]
        public int MAYO { get; set; }

        [DataMember]
        public int JUNIO { get; set; }

        [DataMember]
        public int JULIO { get; set; }

        [DataMember]
        public int AGOSTO { get; set; }

        [DataMember]
        public int SEPTIEMBRE { get; set; }

        [DataMember]
        public int OCTUBRE { get; set; }

        [DataMember]
        public int NOVIEMBRE { get; set; }

        [DataMember]
        public int DICIEMBRE { get; set; }
    }
}
