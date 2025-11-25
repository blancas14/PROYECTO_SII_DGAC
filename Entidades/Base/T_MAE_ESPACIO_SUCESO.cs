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
    public partial class T_MAE_ESPACIO_SUCESO
    {
        [DataMember]
        [Display(Name = "Espacio")]
        public int ID_ESPACIO_SUCESO { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
