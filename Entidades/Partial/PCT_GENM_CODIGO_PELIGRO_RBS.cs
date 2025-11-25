using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_CODIGO_PELIGRO_RBS
    {
        public T_GENM_CODIGO_PELIGRO_RBS() { }

        [DataMember]
        public string XID_CODIGO_PELIGRO_RBS { get; set; }

        [DataMember]
        public string XID_CONTENIDO_LISTA_DSA { get; set; }

        [DataMember]
        public string XID_ESTADO_RBS { get; set; }

        [DataMember]
        public string XID_LISTA_VERIFICACION_DSA { get; set; }        

        [DataMember]
        [Display(Name = "Código")]
        public string XID_PELIGRO_RBS { get; set; }

        [DataMember]
        [Display(Name = "EI / IdR")]
        public List<string> l_T_MAE_ESTADO_RBS_Idx { get; set; }

        [DataMember]        
        public List<T_MAE_ESTADO_RBS> l_T_MAE_ESTADO_RBS { get; set; }

       
        [DataMember]        
        public List<T_GENM_PELIGRO_RBS> l_T_GENM_PELIGRO_RBS { get; set; }

    }
}
