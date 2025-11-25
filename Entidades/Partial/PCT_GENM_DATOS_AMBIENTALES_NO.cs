using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_DATOS_AMBIENTALES_NO
    {
        public T_GENM_DATOS_AMBIENTALES_NO(){}

        [DataMember]
        public string XID_DATOS_AMBIENTALES_NO { get; set; }

        [DataMember]
        public string XID_SUCESO_NO { get; set; }

        [DataMember]
        public string XID_TIPO_PRECIPITACION { get; set; }

        [DataMember]
        public string XID_TIPO_INTENSIDAD { get; set; }

        [DataMember]
        public string XID_ESTADO_PISTA { get; set; }

        [DataMember]
        public string XID_TIPO_CATEGORIA { get; set; }

        [DataMember]
        public string XID_TIPO_HELADA { get; set; }

        [DataMember]
        public string XID_TIPO_TURBULENCIA { get; set; }

        [DataMember]
        public string XID_TIPO_VISIBILIDAD { get; set; }

        [DataMember]
        public string XID_TIPO_NIEBLA { get; set; }

        [DataMember]
        public int ITEM { get; set; }

        [DataMember]
        public string XID_TIPO_NUBE { get; set; }

        [DataMember]
        public string DESC_TIPO_NUBE { get; set; }

        [DataMember]
        public string DESC_TIPO_PREIPITACION { get; set; }

        [DataMember]
        public string DESC_TIPO_INTENSIDAD { get; set; }

        [DataMember]
        public string DESC_ESTADO_PISTA { get; set; }

        [DataMember]
        public string DESC_TIPO_CATEGORIA { get; set; }

        [DataMember]
        public string DESC_TIPO_VISIBILIDAD { get; set; }

        [DataMember]
        public string DESC_TIPO_NIEBLA { get; set; }

        [DataMember]
        public string DESC_TIPO_HELADA { get; set; }

        [DataMember]
        public string DESC_TIPO_TURBULENCIA { get; set; }

        [DataMember]
        public string COD_SUCESO { get; set; }

        [DataMember]
        public int FLG_ENVIADO { get; set; }

    }
}
