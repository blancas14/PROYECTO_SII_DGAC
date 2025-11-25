using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class  T_MAE_NACIONALIDAD
    {
        public T_MAE_NACIONALIDAD() { }

        [DataMember]
        public string XID_NACIONALIDAD { get; set; }

        //PARA LOS CONTACTOS
        [DataMember]
        public string XID_CNACIONALIDAD { get; set; }
    }
}
