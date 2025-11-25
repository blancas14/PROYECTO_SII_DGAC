using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_MENSAJE_PUBLICACION
    {
        public T_GENM_MENSAJE_PUBLICACION()
        { }

        [DataMember]
        public string CANTIDAD_MENSAJE { get; set; }
    }
}
