using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class BEPlanMeses
    {
        [DataMember]
        public string DESC_EMPRESA { get; set; }

        [DataMember]
        public string DESC_TIPO_INSPECCION { get; set; }

        [DataMember]
        public int ENERO_P { get; set; }

        [DataMember]
        public int ENERO_C { get; set; }

        [DataMember]
        public int FEBRERO_P { get; set; }

        [DataMember]
        public int FEBRERO_C { get; set; }

        [DataMember]
        public int MARZO_P { get; set; }

        [DataMember]
        public int MARZO_C { get; set; }

        [DataMember]
        public int ABRIL_P { get; set; }

        [DataMember]
        public int ABRIL_C { get; set; }

        [DataMember]
        public int MAYO_P { get; set; }

        [DataMember]
        public int MAYO_C { get; set; }

        [DataMember]
        public int JUNIO_P { get; set; }

        [DataMember]
        public int JUNIO_C { get; set; }

        [DataMember]
        public int JULIO_P { get; set; }

        [DataMember]
        public int JULIO_C { get; set; }

        [DataMember]
        public int AGOSTO_P { get; set; }

        [DataMember]
        public int AGOSTO_C { get; set; }

        [DataMember]
        public int SETIEMBRE_P { get; set; }

        [DataMember]
        public int SETIEMBRE_C { get; set; }

        [DataMember]
        public int OCTUBRE_P { get; set; }

        [DataMember]
        public int OCTUBRE_C { get; set; }

        [DataMember]
        public int NOVIEMBRE_P { get; set; }

        [DataMember]
        public int NOVIEMBRE_C { get; set; }

        [DataMember]
        public int DICIEMBRE_P { get; set; }

        [DataMember]
        public int DICIEMBRE_C { get; set; }

        [DataMember]
        public int TOTAL_P { get; set; }

        [DataMember]
        public int TOTAL_C { get; set; }

    }
}
