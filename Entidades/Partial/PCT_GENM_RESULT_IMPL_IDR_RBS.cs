using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_RESULT_IMPL_IDR_RBS
    {
        public T_GENM_RESULT_IMPL_IDR_RBS() { }

        [DataMember]
        public string XID_RESULT_IMPL_IDR_RBS { get; set; }

        [DataMember]
        public string DESC_LISTA { get; set; }

        [DataMember]
        public string NOMBRE_LISTA { get; set; }

        [DataMember]
        public int No_aplicable_IdR { get; set; }

        [DataMember]
        public int Implementado_IdR { get; set; }

        [DataMember]
        public int No_implementado_1 { get; set; }

        [DataMember]
        public int No_implementado_2 { get; set; }

        [DataMember]
        public int No_implementado_3 { get; set; }

        [DataMember]
        public int No_implementado_4 { get; set; }

        [DataMember]
        public int No_implementado_5 { get; set; }

        [DataMember]
        public string Ratio { get; set; }

        [DataMember]
        public string Condicion { get; set; }


    }
}
