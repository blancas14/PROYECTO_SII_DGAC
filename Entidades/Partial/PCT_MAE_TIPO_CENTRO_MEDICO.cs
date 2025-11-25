using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_CENTRO_MEDICO
    {
        public T_MAE_TIPO_CENTRO_MEDICO()
        { }

        [DataMember]
        public string XID_TIPO_CENTRO_MEDICO { get; set; }

        [DataMember]
        public string DESCRIPCION_ESTADO { get; set; }
    }
}
