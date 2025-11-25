using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_CARPETA_COMPARTIDA
    {
        public T_GEND_CARPETA_COMPARTIDA()
        {
        }

        [DataMember]
        public string XID_CARPETA_COMPARTIDA { get; set; }

        [DataMember]
        public string XID_CARPETA_DGAC { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public List<T_GENM_USUARIO> T_Genm_Usuario { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_NATURAL> T_Genm_Persona_Natural { get; set; }

        [DataMember]        
        public string FULLNAME_PERSONA_NATURAL { get; set; }

        [DataMember]
        public int ID_PERSONA_NATURAL { get; set; }

        [DataMember]
        public string LOGIN { get; set; }

        [DataMember]
        public string XID_PERMISOS { get; set; }

        [DataMember]
        public string FLG_REGISTRAR { get; set; }

        [DataMember]
        public string FLG_BORRAR { get; set; }

        [DataMember]
        public string FLG_DESCARGAR { get; set; }

        [DataMember]
        public int ID_PERFIL { get; set; }
    }
}
