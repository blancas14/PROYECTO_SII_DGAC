using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_ACTIVIDAD_AUTORIZAC
    {
        public T_MAE_TIPO_ACTIVIDAD_AUTORIZAC()
        { }

        [DataMember]
        public string XID_TIPO_ACTIVIDAD_AUTORIZAC { get; set; }

    }
}
