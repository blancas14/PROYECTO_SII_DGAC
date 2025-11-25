using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_OFICIO_INSPECCION_PS
    {
        public T_GENM_OFICIO_INSPECCION_PS(){}

        [DataMember]
        public string XID_OFICIO_INSPECCION_PS { get; set; }

        [DataMember]
        public string XID_INSPECCION_PS { get; set; }

        [DataMember]
        public string XFECHA_OFICIO { get; set; }

        [DataMember]
        public string NOMBRE_REPRESENTANTE { get; set; }

        [DataMember]
        public string NOMBRE_INSPECTOR { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string DESC_CARGO_INSPECTOR { get; set; }

        [DataMember]
        public string DESC_ACRONIMO { get; set; }

        [DataMember]
        public string DESC_CARGO_CONTACTO { get; set; }

        [DataMember]
        public string DESC_ANIO { get; set; }

        [DataMember]
        public string DESC_ANIO_PS { get; set; }

        [DataMember]
        public string DESC_DECENIO { get; set; }

        [DataMember]
        public int ID_USUARIO { get; set; }

        [DataMember]
        public string XID_PLAN_ANUAL_PS { get; set; }

        [DataMember]
        public string CORREO { get; set; }
    }
}
