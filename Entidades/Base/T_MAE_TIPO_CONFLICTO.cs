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
    public partial class T_MAE_TIPO_CONFLICTO
    {
        [DataMember]
        [Display(Name = "Conflicto")]
        public int ID_TIPO_CONFLICTO { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
