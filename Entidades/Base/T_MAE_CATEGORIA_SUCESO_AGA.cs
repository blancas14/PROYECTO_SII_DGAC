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
    public partial class T_MAE_CATEGORIA_SUCESO_AGA
    {
        [DataMember]
        [Display(Name = "Categoría")]
        public int ID_CATEGORIA_SUCESO_AGA { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
