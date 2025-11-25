using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_DET_CONTENEDOR_DSA
    {
        [DataMember]
        public int ID_DET_CONTENEDOR_DSA { get; set; }

        [DataMember]
        public int ID_CONTENIDO_LISTA_DSA { get; set; }

        [DataMember]
        public int ID_CONTENEDOR_DSA { get; set; }
        
        [DataMember]
        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        
        [DataMember]
        public DateTime FEC_REG { get; set; }
        
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        
        [DataMember]
        public DateTime FEC_ACT { get; set; }
        
        [DataMember]        
        [Display(Name = "Descripcion")]
        public List<int> ID_CONTENEDORES_DSA { get; set; }
    }
}
