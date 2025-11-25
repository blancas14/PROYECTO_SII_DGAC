using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class BEIndiceCumplimiento
    {
        [DataMember]
        public int ID_PLAN_VIGILANCIA_DS { get; set; }

        [DataMember]
        public int ID_GIRO { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public int ID_TIPO_INSPECCION { get; set; }

        [DataMember]
        public string DES_GIRO { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string DES_TIPO_INSPECCION { get; set; }

        [DataMember]
        public double NIVEL_1 { get; set; }

        [DataMember]
        public double NIVEL_2 { get; set; }

        [DataMember]
        public double NIVEL_3 { get; set; }

        [DataMember]
        public double NIVEL_TOTAL { get; set; }

        [DataMember]
        public int CANT_TIPO_INSPECCION { get; set; }

        [DataMember]
        public double TOTAL_SUMA { get; set; }

        [DataMember]
        public double INDICE_CUMPLE { get; set; }

        [DataMember]
        public int ID_ANO { get; set; }

        [DataMember]
        public string DES_ANO { get; set; }

        [DataMember]
        public List<BEIndiceCumplimiento> l_Indice_Cumplimiento { get; set; }

    }
}
