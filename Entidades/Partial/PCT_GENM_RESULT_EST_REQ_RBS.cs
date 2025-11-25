using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_RESULT_EST_REQ_RBS
    {
        public T_GENM_RESULT_EST_REQ_RBS() { }

        [DataMember]
        public string XID_RESULT_EST_REQ_RBS { get; set; }

        [DataMember]
        public string DESC_LISTA { get; set; }

        [DataMember]
        public string NOMBRE_LISTA { get; set; }

        [DataMember]
        public int Satisfactorio { get; set; }

        [DataMember]
        public int No_Satisfactorio { get; set; }

        [DataMember]
        public int No_Aplicable { get; set; }

        [DataMember]
        public string Nivel_Cumplimiento { get; set; }

        [DataMember]
        public string Condicion { get; set; }


    }
}
