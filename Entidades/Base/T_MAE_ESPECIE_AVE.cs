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
    public partial class T_MAE_ESPECIE_AVE
    {
        [DataMember]
        public int ID_ESPECIE_AVE { get; set; }

        [DataMember]
        [Display(Name = "Nombre Común")]
        public string NOMBRE_COMUN { get; set; }

        [DataMember]
        [Display(Name = "Nombre Científico")]
        public string NOMBRE_CIENTIFICO { get; set; }
    }
}
