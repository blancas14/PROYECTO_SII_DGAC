using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Charts
{

    public class BE_BasicLine
    {
        /*CLASE DEFINIDA PARA LA ABSCISA*/
        [DataContract]
        public class _xAxis
        {
            [DataMember]
            public Dictionary<string, string> title { get; set; }

            [DataMember]
            public Dictionary<string, List<string>> categories { get; set; }
        }

        /*CLASE DEFINIDA PARA LA ORDENADA*/
        [DataContract]
        public class _yAxis
        {
            [DataMember]
            public Dictionary<string, string> title { get; set; }
        }

        /*CLASE DEFINIDA PARA LA DATA*/
        [DataContract]
        public class series
        {
            [DataMember]
            public Dictionary<string, string> name { get; set; }

            [DataMember]
            public Dictionary<string, List<decimal>> data { get; set; }
        }

        /*CLASE DEFINIDA PARA EL GRAFICO (LINEA BASICA)*/
        [DataContract]
        public class BasicLine
        {
            [DataMember]
            public Dictionary<string, string> title { get; set; }

            [DataMember]
            public Dictionary<string, string> subtitle { get; set; }

            [DataMember]
            public Dictionary<string, _xAxis> xAxis { get; set; }

            [DataMember]
            public _yAxis yAxis { get; set; }

            [DataMember]
            public List<series> series { get; set; }

        }
    }

    
}
