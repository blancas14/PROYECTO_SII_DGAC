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
    public partial class T_MAE_CATEGORIA_SUCESO_NAV
    {
        [DataMember]
        [Display(Name = "Categoria")]
        public int ID_CATEGORIA_SUCESO_NAV { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
