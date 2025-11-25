using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;


namespace Entidades
{
    public partial class T_MAE_TIPO_TRAMITE
    {
        public T_MAE_TIPO_TRAMITE()
        { }

        [DataMember]
        public string XID_TIPO {get; set;}

    }
}
