using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public class BENaveAeronaveSunarp
    {
        [DataMember]
        public string matricula { get; set; }

        [DataMember]
        public string oficina { get; set; }

        [DataMember]
        public string numeroPartida { get; set; }

        [DataMember]
        public string registro { get; set; }

        [DataMember]
        public string libro { get; set; }

        [DataMember]
        public string numeroSerie { get; set; }

        [DataMember]
        public string modelo { get; set; }
    }
}
