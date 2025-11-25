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
    public partial class T_MAE_TURNO_EXAMEN_PVE : BEPaginacion
    {
        [DataMember]
        public int ID_TURNO_EXAMEN_PVE { get; set; }

        [DataMember]
        public int ID_TIPO_EXAMEN_PVE { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Turno es obligatorio.")]
        [MaxLength(5, ErrorMessage = "El campo Turno debe ser un tipo de cadena o matriz con una longitud máxima de '5'.")]
        [RegularExpression("^([0-1]?[0-9]|2[0-3]):[0-5][0-9]$", ErrorMessage = "El campo Turno no es una Hora válida.")]
        public string HORA_INICIAL { get; set; }

        [DataMember]
        public int TIEMPO_TOTAL { get; set; }

        [DataMember]
        [Range(1, int.MaxValue, ErrorMessage = "El campo Capacidad debe ser mayor que cero.")]
        public int CAPACIDAD { get; set; }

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
