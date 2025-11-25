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
    public partial class T_GEND_DET_RAP_RAI
    {
        [DataMember]
        public int ID_DET_RAP_RAI { get; set; }

        [DataMember]
        public int ID_DATOS_RAI { get; set; }

        [DataMember]
        public int ID_RAP_RAI { get; set; }

        [DataMember]
        public int ID_EDICION_RAP { get; set; }

        [DataMember]
        public int ID_REVISION_RAP { get; set; }

        [DataMember]
        public int ID_CAPITULO_RAP { get; set; }

        [DataMember]
        public int ID_NUMERO_I_RAP { get; set; }

        [DataMember]
        public string PUNTO_RAP { get; set; }

        [DataMember]
        public int ID_NUMERO_F_RAP { get; set; }

        [DataMember]
        public int ID_LETRA_RAP { get; set; }

        [DataMember]
        public int ID_SECUENCIA_RAP { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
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
