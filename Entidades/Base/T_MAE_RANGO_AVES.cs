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
    public partial class T_MAE_RANGO_AVES
    {
        [DataMember]
        [Display(Name = "Rango")]
        public int ID_RANGO_AVES { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
