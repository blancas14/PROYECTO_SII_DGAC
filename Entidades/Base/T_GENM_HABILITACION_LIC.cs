using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_HABILITACION_LIC : BEPaginacion
    {
        [DataMember]
        public int ID_HABILITACION_LIC { get; set; }

        [DataMember]
        [Display(Name = "Tipo Habilitación")]
        public int ID_TIPO_HABILITACION_LIC { get; set; }

        [DataMember]
        public int ID_LICENCIA { get; set; }

        [DataMember]
        [Display(Name="Fecha Expedición")]
        public DateTime FECHA_EXPEDICION { get; set; }

        [DataMember]
        [Display(Name = "Observación")]
        public string OBSERVACION { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public bool FLG_SUSPENCION { get; set; }

        [DataMember]
        public bool FLG_SUSPENCION_LICENCIA { get; set; }

        [DataMember]
        public bool FLG_HISTORICO { get; set; }

        [DataMember]
        public bool FLG_EDITAR { get; set; }

        [DataMember]
        [Display(Name = "Secuencia")]
        public int? NRO_ORDEN { get; set; }

        [DataMember]
        public string XNRO_ORDEN { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        [Display(Name = "Procedencia")]
        public int? ID_PERSONA_JURIDICA { get; set; }
    }
}
