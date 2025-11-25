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
    public partial class T_MAE_ARCHIVO_EXAMEN_PVE
    {
        [DataMember]
        public int ID_ARCHIVO_EXAMEN_PVE { get; set; }

        [DataMember]
        public int ID_TIPO_ARCHIVO_PVE { get; set; }

        [DataMember]
        public int P_ID_ARCHIVO_EXAMEN_PVE { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Descripción es obligatorio.")]
        [MaxLength(300, ErrorMessage = "El campo Descripción debe ser un tipo de cadena o matriz con una longitud máxima de '300'.")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public int TAMANO { get; set; }

        [DataMember]
        public string URL_ARCHIVO { get; set; }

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
