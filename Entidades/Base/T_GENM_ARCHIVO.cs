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
    public partial class T_GENM_ARCHIVO : BEPaginacion
    {
        [DataMember]
        public int ID_ARCHIVO { get; set; }

        [DataMember]
        [Required]
        public string NOMBRE { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        public string XFEC_REG { get; set; }

        public string XFEC_ACT { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime? FEC_ACT { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public bool FLG_CTSIG { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }

        public List<T_GENM_ARCHIVO> l_Genm_Usuario { get; set; }

        public List<T_GENM_ARCHIVO> l_Genm_Archivo { get; set; }

        public bool SELECTED { get; set; }

        public int RNUM { get; set; }

        public HttpPostedFileBase DocumentoAdjunto { get; set; }

        public string SYS_GUID { get; set; }

        [Display(Name = "ESTADO ARCHIVO")]
        public int ID_MOTIVO_ENVIO_ARCHIVO { get; set; }

        public string MOTIVO_ENVIO_ARCHIVO { get; set; }

        [DataMember]
        public bool FLG_DIRECTORIO { get; set; }

        [DataMember]
        public int ID_DIRECTORIO { get; set; }
    }
}
