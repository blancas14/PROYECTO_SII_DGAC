using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_MODELO_TIPO_AERONAVE_PA
    {
        public T_MAE_MODELO_TIPO_AERONAVE_PA()
        { }
        [DataMember]
        public string XMODELOTIPOAERONAVEPA { get; set; }
        [DataMember]
        [Required(ErrorMessage = "Debe Seleccionar el Tipo de Aeronave")]
        public string XTIPOAERONAVEPA { get; set; }
        [DataMember]
        [Required(ErrorMessage = "Debe Seleccionar el Fabricante")]
        public string XFABRICANTEPA { get; set; }
        [DataMember]
        [Display(Name = "Tipo de Aeronave")]
        public string DESTIPOAERONAVEPA { get; set; }
        [DataMember]
        [Display(Name = "Fabricante")]
        public string DESFABRICANTEPA { get; set; }
        [DataMember]
        public int ID_TIPO_MODELO_PA { get; set; }
    }
}
