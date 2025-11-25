using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_UNIDAD_MEDIDA
    {
        public T_MAE_UNIDAD_MEDIDA() { }

        [DataMember]
        public string XUNIDAD_MEDIDA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "Debe Seleccionar el Tipo de Unidad Medida")]
        public string XTIPOUNIDADMEDIDA { get; set; }

        [DataMember]
        [Display(Name = "Tipo Unidad Medida")]
        public string DESTIPOUNIDADMEDIDA { get; set; }
    }
}
