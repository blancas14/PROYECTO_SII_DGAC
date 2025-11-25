using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;


namespace Entidades
{
    public partial class T_MAE_TIPO_EXAMEN_MEDICO
    {
        public T_MAE_TIPO_EXAMEN_MEDICO() { }

        [DataMember]
        public string XID_TIPO_EXAMEN_MEDICO { get; set; }

        [DataMember]
        public string DESCRIPCION_ESTADO { get; set; }
    }
}
