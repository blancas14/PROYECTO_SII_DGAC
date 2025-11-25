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
    public partial class T_MAE_SERVICIO_AFECTADO
    {
        [DataMember]
        [Display(Name = "Servicio Afectado")]
        public int ID_SERVICIO_AFECTADO { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
