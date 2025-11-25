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
    public partial class T_MAE_OBSTRUCCION_AUT : BEPaginacion
    {
        [DataMember]
        public int ID_OBSTRUCCION_AUT { get; set; }

        [DataMember]
        [Display(Name="Obstruccion")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [Display(Name = "Habilitado?")]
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
