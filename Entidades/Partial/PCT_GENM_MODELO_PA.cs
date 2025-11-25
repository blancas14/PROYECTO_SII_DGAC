using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_MODELO_PA
    {
        public T_GENM_MODELO_PA()
        {
        }

        [DataMember]
        public string XMODELOPA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "Debe Seleccionar el Fabricante")]
        public string XFABRICANTEPA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "Debe Seleccionar el Tipo de Modelo")]
        public string XIDTIPOMODELOPA { get; set; }

        [DataMember]
        [Display(Name = "Tipo de Modelo")]
        public string DESTIPMODELPA { get; set; }

        [DataMember]
        [Display(Name = "Fabricante")]
        public string DESFABRICANTEPA { get; set; }

        [DataMember]
        [Display(Name = "Tipo Aeronave")]
        public List<T_MAE_TIPO_AERONAVE_PA> l_Tipo_Aeronave { get; set; }

        [DataMember]
        [Display(Name = "Fabricante")]
        public List<T_GENM_FABRICANTE_PA> l_Fabricante { get; set; }

        [DataMember]
        [Display(Name = "Tipo Modelo")]
        public List<T_MAE_TIPO_MODELO_PA> l_Tipo_Modelo { get; set; }

        [DataMember]
        public string XID_TIPO_AERONAVE { get; set; }

        [DataMember]
        public string XID_FABRICANTE_PA { get; set; }

    }
}
