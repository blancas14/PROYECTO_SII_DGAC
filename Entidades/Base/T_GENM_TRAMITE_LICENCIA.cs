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
    public partial class T_GENM_TRAMITE_LICENCIA : BEPaginacion
    {
        [DataMember]
        public int ID_TRAMITE_LICENCIA { get; set; }

        [DataMember]
        public int ID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        public int ID_LICENCIA { get; set; }

        [DataMember]
        [Range(1, int.MaxValue, ErrorMessage = "El campo Tipo de Trámite es obligatorio.")]
        public int ID_TIPO_TRAMITE_LICENCIA { get; set; }

        [DataMember]
        public int? ID_HABILITACION_LIC { get; set; }

        [DataMember]
        public int? ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        [Range(1, int.MaxValue, ErrorMessage = "El campo Grupo de Trámite es obligatorio.")]
        public int ID_GRUPO_TRAMITE_LICENCIA { get; set; }

        [DataMember]
        public DateTime FECHA_ENTREGA { get; set; }

        [DataMember]
        [Range(1, int.MaxValue, ErrorMessage = "El campo Tiempo es obligatorio.")]
        public int TIEMPO { get; set; }

        [DataMember]
        public bool FLG_TRAMITE_ONLINE { get; set; }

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
