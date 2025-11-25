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
    public partial class T_GEND_ENFERMEDAD_FICHA
    {
        [DataMember]
        public int ID_ENFERMEDAD_FICHA { get; set; }

        [DataMember]
        public int ID_FICHA_EXAMEN { get; set; }

        [DataMember]
        public int ID_ENFERMEDAD { get; set; }

        [DataMember]
        public int ID_ADVERBIO { get; set; }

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
