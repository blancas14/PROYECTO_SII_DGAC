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
    public partial class T_MAE_INCIDENCIA_SISTEMA
    {
        [DataMember]
        [Display(Name = "Incidencia")]
        public int ID_INCIDENCIA_SISTEMA { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
