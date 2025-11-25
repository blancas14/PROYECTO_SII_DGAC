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
    public partial class T_GENM_EXAMEN_TEORICO_PVE : BEPaginacion
    {
        [DataMember]
        public int ID_EXAMEN_TEORICO_PVE { get; set; }

        [DataMember]
        public int ID_USUARIO_PVE { get; set; }

        [DataMember]
        public int ID_CATEGORIA_PVE { get; set; }

        [DataMember]
        public int ID_ESTADO_EXAMEN_PVE { get; set; }

        [DataMember]
        public string COD_EXAMEN_TEORICO { get; set; }

        [DataMember]
        public string APE_NOMBRES { get; set; }

        [DataMember]
        public DateTime FECHA_EVALUACION { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Hora Inicial es obligatorio.")]
        [MaxLength(5, ErrorMessage = "El campo Hora Inicial debe ser un tipo de cadena o matriz con una longitud máxima de '5'.")]
        [RegularExpression("^([0-1]?[0-9]|2[0-3]):[0-5][0-9]$", ErrorMessage = "El campo Hora Inicial no es una fecha válida.")]
        public string HORA_INICIAL { get; set; }

        [DataMember]
        public string HORA_FINAL { get; set; }

        [DataMember]
        public DateTime FECHA_FIN_PROGRAMADO { get; set; }

        [DataMember]
        public string NOMBRE_PC { get; set; }

        [DataMember]
        public int NOTA { get; set; }

        [DataMember]
        public int NRO_EXAMEN_CATEGORIA { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public bool FLG_HISTORICO { get; set; }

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
