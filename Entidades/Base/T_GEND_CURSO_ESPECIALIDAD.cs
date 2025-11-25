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
    public partial class T_GEND_CURSO_ESPECIALIDAD : BEPaginacion
    {
        [DataMember]
        public int ID_CURSO_ESPECIALIDAD { get; set; }

        [DataMember]
        public int ID_DPROGRAMA_ESPECIALIDAD { get; set; }

        [DataMember]
        [Display(Name="Programa del Curso")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [Display(Name = "Temario / Referencia")]
        public string TEMARIO { get; set; }

        [DataMember]
        [Display(Name = "Tema")]
        public int  ID_CONDICION_TEMA { get; set; }

        [DataMember]
        [Display(Name = "Contempla Horas?")]
        public bool FLG_HORAS { get; set; }

        [DataMember]
        public int HORAS { get; set; }

        [DataMember]
        public int MINUTOS { get; set; }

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
