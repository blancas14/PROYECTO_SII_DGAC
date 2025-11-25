using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_RAP
    {
        public T_GENM_RAP() { }

        [DataMember]
        [Display(Name = "Rap")]
        public string XRAP { get; set; }

        [DataMember]
        public List<T_GENM_GIRO> T_GENM_GIROS { get; set; }

        [DataMember]
        [Required]
        [Display(Name = "Giros")]
        public List<int> ID_GIROS { get; set; }
    }
}
