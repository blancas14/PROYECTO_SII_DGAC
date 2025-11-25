using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_ALERTA_JIAC
    {
        public T_GENM_ALERTA_JIAC()
        { }

        [DataMember]
        public string XID_ALERTA { get; set; }

        [DataMember]
        public string DESCRIPCION_ESTADO { get; set; }

        [DataMember]
        public string DESCRIPCION_CORREO { get; set; }
        
        [DataMember]
        public bool FLG_EDITAR { get; set; }
    }
}
