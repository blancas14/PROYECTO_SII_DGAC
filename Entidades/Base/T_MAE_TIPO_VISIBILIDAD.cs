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
    public partial class T_MAE_TIPO_VISIBILIDAD
    {
        [DataMember]
        [Display(Name = "Condicion Visibilidad")]
        public int ID_TIPO_VISIBILIDAD { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
