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
    public partial class T_MAE_TAMANO_AVE
    {
        [DataMember]
        [Display(Name = "Tamaño")]
        public int ID_TAMANO_AVE { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
