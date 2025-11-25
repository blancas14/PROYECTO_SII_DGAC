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
    public partial class T_MAE_SITUACION_AVE
    {
        [DataMember]
        [Display(Name = "Situacion")]
        public int ID_SITUACION_AVE { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
