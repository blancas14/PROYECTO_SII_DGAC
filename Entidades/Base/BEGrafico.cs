using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class BEGrafico
    {
        [DataMember]
        public string NOMBRE_INSPECTOR { get; set; }

        [DataMember]
        public int PLANIFICADA { get; set; }

        [DataMember]
        public int CUMPLIDO { get; set; }

        [DataMember]
        public int POR_CUMPLIR { get; set; }

        [DataMember]
        public string PORCENTAJE_CUMPLIDO { get; set; }

        [DataMember]
        public string PORCENTAJE_POR_CUMPLIR { get; set; }

        [DataMember]
        public int NO_PROGRAMADO { get; set; }

        [DataMember]
        public int PLANIFI_NO_PROGRAMADO { get; set; }

        [DataMember]
        public int TOTAL_INSP_CON_DIS { get; set; }

        [DataMember]
        public int TOTAL_INSP_SIN_DIS { get; set; }
    }
}
