using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GENM_PROGRAMA_ESPECIALIDAD : BEPaginacion
    {
        [DataMember]
        public int ID_MPROGRAMA_ESPECIALIDAD { get; set; }

        [DataMember]
        public int ID_DIRECCION_COORDINACION { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string CODIGO_PROGRAMA { get; set; }

        [DataMember]
        public string OBSERVACION { get; set; }

        [DataMember]
        public DateTime FECHA_INICIO { get; set; }

        [DataMember]
        [Display(Name="Situación")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public bool FLG_ACTIVO { get; set; }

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
