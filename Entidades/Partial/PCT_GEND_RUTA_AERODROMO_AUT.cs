using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_RUTA_AERODROMO_AUT
    {
        public T_GEND_RUTA_AERODROMO_AUT() { }

        [DataMember]
        public string XID_RUTA_AERODROMO { get; set; }
        [DataMember]
        public string XID_PERMISO_VUELO { get; set; }
        //ESTADA
        [DataMember]
        [Display(Name="Aeropuerto de origen antes de ingreso a Perú / Origin airport before entering to Peruvian territory ")]
        [Required(ErrorMessage="Debe seleccionar un aeropuerto de Origen")]
        public string XID_ID_AERODROMO_ORIGEN { get; set; }
        [DataMember]
        public string OACI_ORIGEN { get; set; }
        [DataMember]
        [Display(Name = "Aeropuerto destino posterior a Perú / Destination airport after departure from Peruvian territory")]
        [Required(ErrorMessage = "Debe seleccionar un aeropuerto de Destino")]
        public string XID_ID_AERODROMO_DESTINO { get; set; }
        [DataMember]
        public string OACI_DESTINO { get; set; }
        //SALIDA
        [DataMember]
        [Display(Name = "Aeropuerto de ingreso a territorio Peruano / Entrance airport to Peruvian territory")]
        public string XID_ID_AERODROMO_ORIGEN_2 { get; set; }
        [DataMember]
        [Display(Name = "Aeropuerto de salida del territorio Peruano / Departure airport from Peruvian territory")]
        public string XID_ID_AERODROMO_DESTINO_2 { get; set; }

        [DataMember]
        [Display(Name = "Fecha de entrada / Arrival date to Peruvian territory")]
        public DateTime FECHA_ARRIBO { get; set; }
        [DataMember]
        [Display(Name = "Fecha de entrada / Arrival date to Peruvian territory")]
        public string XFECHA_ARRIBO { get; set; }

        [DataMember]
        [Display(Name = "Fecha de salida / Departure date from national territory")]
        public DateTime FECHA_DESPEGUE { get; set; }
        [DataMember]
        [Display(Name = "Fecha de salida / Departure date from national territory")]
        public string XFECHA_DESPEGUE { get; set; }

        [DataMember]
        public string DESC_AERODROMO_ORIGEN { get; set; }
        [DataMember]
        public string DESC_AERODROMO_DESTINO { get; set; }

        [DataMember]
        public string XF_LUN { get; set; }
        [DataMember]
        public string XF_MAR { get; set; }
        [DataMember]
        public string XF_MIE { get; set; }
        [DataMember]
        public string XF_JUE { get; set; }
        [DataMember]
        public string XF_VIE { get; set; }
        [DataMember]
        public string XF_SAB { get; set; }
        [DataMember]
        public string XF_DOM { get; set; }

        [DataMember]
        [Display(Name = "Frecuencia:")]
        public string XFRECUENCIA { get; set; }
    }
}
