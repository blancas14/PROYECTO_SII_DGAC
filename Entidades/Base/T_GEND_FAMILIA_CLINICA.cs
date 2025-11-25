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
    public partial class T_GEND_FAMILIA_CLINICA
    {
        [DataMember]
        public int ID_FAMILIA_CLINICA { get; set; }

        [DataMember]
        public int ID_FICHA_EXAMEN { get; set; }

        [DataMember]
        public int ID_PARENTESCO { get; set; }

        [DataMember]
        public int ID_ESTADO_PACIENTE { get; set; }

        [DataMember]
        public int ASMA_ALERGIA { get; set; }

        [DataMember]
        public int CANCER { get; set; }

        [DataMember]
        public int DIABETES { get; set; }

        [DataMember]
        public int CARDIACA { get; set; }

        [DataMember]
        public int DIGESTIVA { get; set; }

        [DataMember]
        public int RENAL { get; set; }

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
