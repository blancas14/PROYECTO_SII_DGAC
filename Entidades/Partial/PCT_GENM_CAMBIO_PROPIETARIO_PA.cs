using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_CAMBIO_PROPIETARIO_PA
    {
        public T_GENM_CAMBIO_PROPIETARIO_PA() { }

        [DataMember]
        public string XCAMBIOPROPIETARIOPA { get; set; }
        [DataMember]
        public string XPERSONAJURIDICAANTERIOR { get; set; }
        [DataMember]
        public string XPERSONAJURIDICANUEVA { get; set; }
        [DataMember]
        public string XAERONAVEPA { get; set; }
        [DataMember]
        public string XCONTREGISTRO { get; set; }
        [DataMember]
        public string XTIPOCAMBIOPA { get; set; }

        [DataMember]
        public string XRAZON_ANTERIOR { get; set; }
        [DataMember]
        public string XRAZON_NUEVA { get; set; }
        [DataMember]
        public string XDESCTIPOCAMBIO { get; set; }

        [DataMember]
        public string XFECHA_EXPEDICION { get; set; }

        [DataMember]
        public string XFECHA_VIGENCIA { get; set; }

        [DataMember]
        public DateTime FECHA_SUNARP { get; set; }
        [DataMember]
        public DateTime FECHA_CONTRATO { get; set; }
        [DataMember]
        public string OBSERVACION_SUNARP { get; set; }
        [DataMember]
        public string DES_TIPO_CAMBIO_PA { get; set; }

    }
}

