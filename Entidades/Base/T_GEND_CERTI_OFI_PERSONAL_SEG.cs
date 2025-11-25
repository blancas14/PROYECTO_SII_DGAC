using Entidades.Helpers;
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
    public partial class T_GEND_CERTI_OFI_PERSONAL_SEG : BEPaginacion
    {
        [DataMember]
        public int ID_CERTI_OFI_PERSONAL_SEG { get; set; }

        [DataMember]
        public int ID_CERTIFICACION_OFICIALES { get; set; }

        [DataMember]
        public int ID_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        [MaxLength(250, ErrorMessage = "El campo Nombres no puede superar los 250 caracteres.")]
        [Uppercase]
        public string NOMBRES { get; set; }

        [DataMember]
        [MaxLength(250, ErrorMessage = "El campo Apellido Paterno no puede superar los 250 caracteres.")]
        [Uppercase]
        public string APELLIDO_PATERNO { get; set; }

        [DataMember]
        [MaxLength(250, ErrorMessage = "El campo Apellido Materno no puede superar los 250 caracteres.")]
        [Uppercase]
        public string APELLIDO_MATERNO { get; set; }

        [DataMember]
        [MaxLength(50, ErrorMessage = "El campo Numero de Documento no puede superar los 50 caracteres.")]
        [Uppercase]
        public string NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        public string URL_ADJUNTO_CERTI_OFI { get; set; }

        [DataMember]
        public bool FLG_REVOCADO { get; set; }

        [DataMember]
        public bool FLG_RENOVACION { get; set; }

        [DataMember]
        [MaxLength(4000, ErrorMessage = "El campo Observación no puede superar los 4000 caracteres.")]
        public string OBSERVACION { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }
    }
}
