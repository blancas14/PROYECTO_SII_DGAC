using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GEND_PROGRAMA_ESPECIALIDAD
    {
        [DataMember]
        public int ID_DPROGRAMA_ESPECIALIDAD { get; set; }

        [DataMember]
        public int ID_MPROGRAMA_ESPECIALIDAD { get; set; }

        [DataMember]
        [Display(Name="Contenido/Dirigido a:")]
        public string CONTENIDO_DIRIGIDO { get; set; }

        [DataMember]
        [Display(Name = "Curso de especialización:")]
        public string NOMBRE_ESPECIALIDAD { get; set; }

        [DataMember]
        [Display(Name = "Objetivo:")]
        public string OBJETIVO_ESPECIALIDAD { get; set; }

        [DataMember]
        [Display(Name = "Frecuencia:")]
        public int FRECUENCIA { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public bool FLG_ACTIVO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public string STR_FRECUENCIA { get; set; }
    }
}
