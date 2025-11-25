using Entidades.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_HDESIGNACION_RESPUESTA
    {
        public T_GEND_HDESIGNACION_RESPUESTA() { }

        [DataMember]
        public string XID_HDESIGNACION_RESPUESTA { get; set; }

        [DataMember]
        public string XID_DESIGNACION_REUNION { get; set; }

        [DataMember]
        public string XID_ITEM_GIRO_AREA { get; set; }

        [DataMember]
        public string XID_AREA_EVALUACION { get; set; }

        [DataMember]
        public string XID_TIPO_DOC_TRAMITE { get; set; }

        [DataMember]
        public string XID_ANO { get; set; }

        [DataMember]
        public string DESC_AREA_EVALUACION { get; set; }

        [DataMember]
        public string DESC_ITEM_EVALUACION { get; set; }

        [DataMember]
        List<BEAutocomplete> l_Versionador { get; set; }

        [DataMember]
        public string STR_NUM_DOC_TRAMITE { get; set; }


        [DataMember]
        public string FLG_EDITAR { get; set; }

        [DataMember]
        public string XFLG_PRESENTO { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string DESC_PROCESO { get; set; }

        [DataMember]
        public string ORDEN_FASE { get; set; }

        [DataMember]
        public List<BEAutocomplete> l_Autocomplete { get; set; }

        [DataMember]
        public string RUC { get; set; }

        [DataMember]
        public string XID_CERTIF_REUNIONES { get;set; }

        [DataMember]
        public string XID_ORDEN { get; set; }
    }
}
