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
    public partial class T_GENM_DATOS_VEHICULO_NO
    {
        [DataMember]
        public int ID_DATOS_VEHICULO_NO { get; set; }

        [DataMember]
        public int ID_SUCESO_NO { get; set; }

        [DataMember]
        [Display(Name = "Vehículo")]
        public string VEHICULO { get; set; }

        [DataMember]
        [Display(Name = "Propietario")]
        public string PROPIETARIO { get; set; }

        [DataMember]
        [Display(Name = "Placa Rodaje")]
        public string PLACA_RODAJE { get; set; }

        [DataMember]
        [Display(Name = "Código Asignado Vehículo")]
        public string CODIGO_AD { get; set; }
    }
}
