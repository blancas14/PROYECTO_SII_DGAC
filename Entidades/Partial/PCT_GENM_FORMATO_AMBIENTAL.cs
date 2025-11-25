using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_FORMATO_AMBIENTAL
    {
        public T_GENM_FORMATO_AMBIENTAL()
        {
        }

        [DataMember]
        public string XID_FORMATO_AMBIENTAL { get; set; }

        [DataMember]
        [Display(Name = "Código")]
        public string CODIGO_FORMATO { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_FORMATO_AMBIENTAL> l_T_MAE_TIPO_FORMATO_AMBIENTAL { get; set; }

        

    }
}
