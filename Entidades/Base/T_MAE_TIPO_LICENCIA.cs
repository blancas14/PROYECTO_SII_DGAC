using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_LICENCIA : BEPaginacion
    {
        [DataMember]
        public int ID_TIPO_LICENCIA { get; set; }

        [DataMember]
        [Display(Name = "Descripción en Español")]
        public string DESCRIPCION_ESPANOL { get; set; }

        [DataMember]
        [Display(Name = "Descripción en Ingles")]
        public string DESCRIPCION_INGLES { get; set; }

        [DataMember]
        [Display(Name = "Tipo Función")]
        public int ID_TIPO_FUNCION { get; set; }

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

        [DataMember]
        [Display(Name = "Perido Vencimiento")]
        public bool FLG_PERIODO_VENCIMIENTO { get; set; }
    }
}
