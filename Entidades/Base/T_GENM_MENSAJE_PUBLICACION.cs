using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_MENSAJE_PUBLICACION
    {
        [DataMember]
        public int ID_MENSAJE_PUBLICACION { get; set; }

        [DataMember]
        public int ID_PUBLICACION { get; set; }

        [DataMember]
        public int ID_MENSAJE_ORIGEN { get; set; }

        [DataMember]
        public int ID_PERSONA_NATURAL { get; set; }

        [DataMember]
        public int ORDEN { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string ARCHIVO_FOTO { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }
                

    }
}
