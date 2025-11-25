using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_HELICOPTERO_PA
    {
        [DataMember]
        public string XHELICOPTERO_PA { get; set; }

        [DataMember]
        public string XAERONAVE_PA { get; set; }

        [DataMember]
        public string XPOSICION_HELICOPTERO_PA { get; set; }

        [DataMember]
        public string XMODELO_PA { get; set; }

        [DataMember]
        public string XFABRICANTE_PA { get; set; }

        [DataMember]
        public string XTIPO_HELICOPTERO_PA { get; set; }

        [DataMember]
        public string DESCRIPCION_FABRICANTE { get; set; }

        [DataMember]
        public string DESCRIPCION_MODELO { get; set; }

        [DataMember]
        public string DESCRIPCION_POSICION { get; set; }

        [DataMember]
        public string DESCRIPCION_TIPO { get; set; }

        [DataMember]
        public List<T_GEND_POSICION_HELICOPTERO_PA> PosicionHelicoptero { get; set; }

    }
}
