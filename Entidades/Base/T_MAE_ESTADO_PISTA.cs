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
    public partial class T_MAE_ESTADO_PISTA
    {
        [DataMember]
        [Display(Name = "Estado")]
        public int ID_ESTADO_PISTA { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
