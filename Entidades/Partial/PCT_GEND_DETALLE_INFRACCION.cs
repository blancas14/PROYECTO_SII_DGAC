using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_DETALLE_INFRACCION
    {
        public T_GEND_DETALLE_INFRACCION() { }

        [DataMember]
        public string XID_DETALLE_INFRACCION { get; set; }

        [DataMember]
        public string XID_INFRACCION { get; set; }

        [DataMember]
        public string XID_RUTA_INFRACCION { get; set; }

        [DataMember]
        public string XID_UNIDAD_ACCION { get; set; }

        [DataMember]
        public string XID_ESTADO_INFRACCION { get; set; }

        [DataMember]
        public string XID_TIPO_DOC_TRAMITE { get; set; }

        [DataMember]
        public string XANO { get; set; }

        [DataMember]
        public string FLG_ARCHIVAR { get; set; }

        [DataMember]
        public string FLG_DISPOSICION { get; set; }

        [DataMember]
        public string FLG_COPIADO { get; set; }

        [DataMember]
        public bool FLG_EDITAR_PASO { get; set; }

        [DataMember]
        public string DESC_RUTA { get; set; }

        [DataMember]
        public string DESC_ESTADO { get; set; }

        [DataMember]
        public string STR_TRAMITE { get; set; }

        [DataMember]
        public string OBSERVACION { get; set; }

        [DataMember]
        public string DATO_OBSERVACION { get; set; }

        [DataMember]
        public string DESC_UNIDAD_ORGANICA { get; set; }

        [DataMember]
        public string DESC_ACCION { get; set; }

        [DataMember]
        public string STR_DOCUMENTO { get; set; }

    }
}
