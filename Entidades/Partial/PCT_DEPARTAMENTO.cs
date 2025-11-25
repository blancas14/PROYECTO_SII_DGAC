using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;


namespace Entidades
{
    public partial class T_GENM_DEPARTAMENTO
    {
        public T_GENM_DEPARTAMENTO() { }

        [DataMember]
        [Display(Name = "Departamento:")]
        public string XDEPARTAMENTO { get; set; }

        [DataMember]
        public string XID_CDEPARTAMENTO { get; set; }
    }
}
