using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_DATOS_TEC_AERONAVE_PA
    {
        public T_GENM_DATOS_TEC_AERONAVE_PA() { }

        [DataMember]
        public string XDATOS_TEC_AERONAVE_PA { get; set; }

        [DataMember]
        public string XAERONAVE_PA { get; set; }

        [DataMember]
        [Display(Name = "Categoría")]
        public string XCATEGORIA_AERONAVE_PA { get; set; }

        [DataMember]
        [Display(Name = "Tipo de Servicio de Aeronave")]
        public string XTIPO_SERVICIO_PA { get; set; }

        [DataMember]
        [Display(Name = "Rap")]
        public string XUTIL_AERONAVE_RAP_PA { get; set; }

        [DataMember]
        public string XUNIDAD_PESO_BASICO_VACIO { get; set; }

        [DataMember]
        public string XUNIDAD_PESO_OPERACIONAL_BAS { get; set; }

        [DataMember]
        public string XUNIDAD_PESO_MAXIMO_TAXEO { get; set; }

        [DataMember]
        public string XUNIDAD_MAXIMO_DECOLAJE { get; set; }

        [DataMember]
        public string XUNIDAD_MAXIMO_ATERRIZAJE { get; set; }

        [DataMember]
        public string XUNIDAD_MAXIMO_CERO_COMBUSTI { get; set; }
    }
}
