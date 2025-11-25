using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_AERONAVE_IDS
    {
        public T_GENM_AERONAVE_IDS()
        { }

        [DataMember]
        public string XID_AERONAVE_IDS { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_TIPO_AERONAVE_PA { get; set; }

        [DataMember]
        public string XID_FABRICANTE_PA { get; set; }

        [DataMember]
        public string XID_MODELO_PA { get; set; }

        [DataMember]
        public string XID_ORIGEN_IDS { get; set; }

        [DataMember]
        public string XID_DESTINO_IDS { get; set; }

        [DataMember]
        public string XID_FUNCIONAMIENTO_IDS { get; set; }

        [DataMember]
        public string XID_SITUACION_IDS { get; set; }


        [DataMember]
        public string XMATRICULA { get; set; }
        
        [DataMember]
        public T_GENM_ACCION_CORRECTIVA_IDS T_GENM_ACCION_CORRECTIVA_IDS { get; set; }

        [DataMember]
        public List<T_GENM_CONDICION_AERONAVE_IDS> T_GENM_CONDICION_AERONAVE_IDS { get; set; }

        [DataMember]
        public T_GENM_ACCION_PREVENTIVA_IDS T_GENM_ACCION_PREVENTIVA_IDS { get; set; }

        [DataMember]
        public T_GENM_SUCESO_AERONAVE_IDS T_GENM_SUCESO_AERONAVE_IDS { get; set; }

        [DataMember]
        public string XFECHA_REGISTRO { get; set; }

        [DataMember]
        public string FLG_CARGO { get; set; }

        [DataMember]
        public string FLG_SITUACION { get; set; }

        [DataMember]
        [Display(Name = "Expediente")]
        public string NUMERO_EXPEDIENTE { get; set; }

        [DataMember]
        public string ITEM { get; set; }

    }
}
