using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public class BEAnexosRS
    {
        [DataMember]
        public string departamento { get; set; }

        [DataMember]
        public string distrito { get; set; }

        [DataMember]
        public string provincia { get; set; }

        [DataMember]
        public string TipoEstablecimiento { get; set; }

        [DataMember]
        public string TipoVia { get; set; }

        [DataMember]
        public string TipoZona { get; set; }

        [DataMember]
        public string Direccion { get; set; }

        [DataMember]
        public string FechaActualizacion { get; set; }

        [DataMember]
        public string IntDepLote { get; set; }

        [DataMember]
        public string LicMunicipal { get; set; }
    }
}
