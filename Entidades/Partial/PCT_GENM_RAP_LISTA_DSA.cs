using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_RAP_LISTA_DSA
    {
        public T_GENM_RAP_LISTA_DSA() { }

        [DataMember]
        public string XID_RAP_LISTA_DSA { get; set; }

        [DataMember]
        [Display(Name = "Descripcion")]
        public string DESCRIPCION_RAP { get; set; }

        [DataMember]
        [Display(Name = "Tipo Sustento")]
        public string XID_TIPO_SUSTENTO { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_SUSTENTO> l_T_MAE_TIPO_SUSTENTO { get; set; }
    }
}
