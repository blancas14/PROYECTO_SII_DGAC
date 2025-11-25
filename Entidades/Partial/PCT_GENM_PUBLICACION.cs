using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PUBLICACION
    {
        public T_GENM_PUBLICACION()
        {
        }

        [DataMember]
        public string XID_PUBLICACION { get; set; }

        [DataMember]
        public string XID_AULA { get; set; }

        [DataMember]
        public int ID_PERSONA_NATURAL { get; set; }

        [DataMember]
        public int ID_MENSAJE_PUBLICACION { get; set; }
        
        [DataMember]
        public string DESC_ARCHIVO { get; set; }

        [DataMember]
        public string ARCHIVO_PUBLICACION { get; set; }

        [DataMember]
        public int ORDEN_COMENTARIO { get; set; }

        [DataMember]
        public string NOMBRE_PUBLICADOR { get; set; }

        [DataMember]
        public string HORA_PUBLICADA { get; set; }
    }

}
