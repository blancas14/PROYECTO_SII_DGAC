using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_ACCESO_WWSS_SERVICE
    {
        public T_GENM_ACCESO_WWSS_SERVICE() { }

        [DataMember]
        public string XID_ACCESO_WWSS_SERVICE { get; set; }

        [DataMember]
        public string XID_USUARIO { get; set; }

        [DataMember]
        [Display(Name = "Colaborador :")]
        public string FULLNAME_PERSONA_NATURAL { get;set; }

        [DataMember]
        public List<T_MAE_WWSS_SERVICE> l_MAE_WWSS_SERVICE { get; set; }

        [DataMember]
        public string LOGIN { get; set; }
    }
}
