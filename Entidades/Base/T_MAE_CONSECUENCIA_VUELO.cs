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
    public partial class T_MAE_CONSECUENCIA_VUELO
    {
        [DataMember]
        [Display(Name = "Consecuencia Vuelo")]
        public int ID_CONSECUENCIA_VUELO { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
