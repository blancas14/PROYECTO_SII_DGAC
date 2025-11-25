using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_REPOSITORIO : BEPaginacion
    {
        [DataMember]
        public int ID_REPOSITORIO { get; set; }

        [DataMember]
        public string NOMBRE { get; set; }

        [DataMember]
        [Required]
        public string ARCHIVO { get; set; }

        [DataMember]
        public int ID_PERSONA_NATURAL { get; set; }

        [DataMember]
        public int ID_CARPETA_DGAC { get; set; }

        [DataMember]
        public int ID_CARPETA_ORIGEN { get; set; }

        [DataMember]
        public string RUTA { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public bool FLG_CTSIG { get; set; }
                

        public string SYS_GUID { get; set; }
                       
        [DataMember]
        public int FLG_DIRECTORIO { get; set; }

        [DataMember]
        public int ID_DIRECTORIO { get; set; }

        [DataMember]
        public int ORDEN { get; set; }
    }

}
