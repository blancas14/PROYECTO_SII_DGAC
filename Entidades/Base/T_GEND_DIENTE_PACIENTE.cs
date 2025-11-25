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
    public partial class T_GEND_DIENTE_PACIENTE
    {
        [DataMember]
        public int ID_DIENTE_PACIENTE { get; set; }
        [DataMember]
        public int ID_FICHA_EXAMEN { get; set; }
        [DataMember]
        public int ID_EVALUACION_CLINICA { get; set; }
        [DataMember]
        public int ID_DIENTE { get; set; }
        [DataMember]
        public int ID_ESTADO_DIENTE { get; set; }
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
