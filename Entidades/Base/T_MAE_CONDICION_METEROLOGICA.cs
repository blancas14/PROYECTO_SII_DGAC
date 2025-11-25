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
    public partial class T_MAE_CONDICION_METEROLOGICA
    {
        [DataMember]
        [Display(Name = "Condicion")]
        public int ID_CONDICION_METEROLOGICA { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
