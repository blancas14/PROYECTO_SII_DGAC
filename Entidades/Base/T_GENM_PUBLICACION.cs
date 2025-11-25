using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_PUBLICACION
    {
        [DataMember]
        public int ID_PUBLICACION { get; set; }

        [DataMember]
        public string TITULO { get; set; }

        [DataMember]
        public string MENSAJE { get; set; }

        [DataMember]
        public string ARCHIVO_FOTO { get; set; }

        [DataMember]
        public int ID_AULA { get; set; }

        [DataMember]
        public int ORDEN { get; set; }

        [DataMember]
        [Display(Name = "Activo?")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }

        public HttpPostedFileBase FilePublicacion { get; set; }

        [DataMember]
        public List<T_GENM_PUBLICACION> l_T_GENM_PUBLICACION { get; set; }

        [DataMember]
        public List<T_GENM_MENSAJE_PUBLICACION> l_T_GENM_MENSAJE_PUBLICACION { get; set; }
 
    }
}
