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
    public partial class T_GENM_VERSION_EXAMEN_PVE
    {
        [DataMember]
        public int ID_VERSION_EXAMEN_PVE { get; set; }

        [DataMember]
        public int ID_EXAMEN_COMLING_PVE { get; set; }

        [DataMember]
        public string COD_EXAMEN_COMLING { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public bool FLG_VALIDADO { get; set; }

        [DataMember]
        public bool FLG_ALEATORIO { get; set; }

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
