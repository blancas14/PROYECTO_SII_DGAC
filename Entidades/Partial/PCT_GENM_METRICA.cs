using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_METRICA
    {
        public T_GENM_METRICA() { }

        [DataMember]
        public DateTime FECHA_INICIO { get; set; }

        [DataMember]
        public DateTime FECHA_FIN { get; set; }

        [DataMember]
        public string XFECHA_INGRESO { get; set; }

        [DataMember]
        public string DESC_MES { get; set; }

        [DataMember]
        public string DESC_ANIO { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string DIA_MES { get; set; }

        [DataMember]
        public int VALOR { get; set; }

        [DataMember]
        public string XFECHA_INICIO { get; set; }

        [DataMember]
        public string XFECHA_FIN { get; set; }

        

    }
}
