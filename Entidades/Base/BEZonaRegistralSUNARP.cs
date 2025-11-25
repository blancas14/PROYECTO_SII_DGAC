using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public class BEZonaRegistralSUNARP
    {
        [DataMember]
        public string COD_ZONA { get; set; }

        [DataMember]
        public string COD_OFICINA { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
