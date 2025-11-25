using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_CIUDAD
    {
        public T_GENM_CIUDAD() { }

        [DataMember]
        [Display(Name = "Ciudad:")]
        public string XCIUDAD { get; set; }

        [DataMember]
        public string XID_PAIS { get; set; }

        [DataMember]
        public int XID_CIUDAD { get; set; }

        [DataMember]
        public string DESPAIS { get; set; }

        [DataMember]
        public List<T_GENM_PAIS> l_T_Genm_Pais { get; set; }

        [DataMember]
        public int ID_USUARIO { get; set; }

    }
}
