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
    public partial class T_GEND_PLAN_ACCION_RAI
    {
        [DataMember]
        public int ID_DET_PLAN_ACCION_RAI { get; set; }

        [DataMember]
        public int ID_PLAN_ACCION_RAI { get; set; }

        [DataMember]
        public string MEDIDAS { get; set; }

        [DataMember]
        public string CAUSAS { get; set; }

        [DataMember]
        public DateTime FECHA_INICIO { get; set; }

        [DataMember]
        public DateTime FECHA_TERMINO { get; set; }

        [DataMember]
        public string RESPONSABLE { get; set; }


        [DataMember]
        [Display(Name = "Activo?")]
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
