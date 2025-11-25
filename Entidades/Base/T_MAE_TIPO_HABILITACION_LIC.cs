using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_HABILITACION_LIC : BEPaginacion
    {
        [DataMember]
        public int ID_TIPO_HABILITACION_LIC { get; set; }

        [DataMember]
        [Display(Name = "Descripcion en Español")]
        public string DESCRIPCION_ESPANOL { get; set; }

        [DataMember]
        [Display(Name = "Descripcion en Ingles")]
        public string DESCRIPCION_INGLES { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }
    }
}
