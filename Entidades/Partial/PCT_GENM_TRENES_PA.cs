using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_TRENES_PA
    {
        public T_GENM_TRENES_PA()
        {
        }
        
        [DataMember]
        public string XTRENES_PA { get; set; }

        [DataMember]
        public string XMODELO_PA { get; set; }

        [DataMember]
        public string XAERONAVE_PA { get; set; }

        [DataMember]
        public string XPOSICION_TRENES_PA { get; set; }

        [DataMember]
        public string XTIPO_TRENES_PA { get; set; }

        [DataMember]
        public string DESCRIPCION_TIPO { get; set; }

        [DataMember]
        public string DESCRIPCION_MODELO { get; set; }

        [DataMember]
        public string DESCRIPCION_POSICION { get; set; }

        [DataMember]
        public List<T_GEND_POSICION_TRENES_PA> PosicionTrenes { get; set; }
    }
}
