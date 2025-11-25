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
    public partial class T_GENM_DATOS_LISTA_DSA : BEPaginacion
    {
        [DataMember]
        public int ID_DATOS_LISTA_DSA { get; set; }

        [DataMember]
        [Display(Name = "Descripción")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [Display(Name = "Codigo")]
        public string CODNOMBRE { get; set; }

        [DataMember]
        [Display(Name = "Div")]
        public string DIVNOMBRE { get; set; }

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
