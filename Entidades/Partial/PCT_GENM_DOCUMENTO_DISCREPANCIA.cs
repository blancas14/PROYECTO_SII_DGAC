using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_DOCUMENTO_DISCREPANCIA
    {
        public T_GENM_DOCUMENTO_DISCREPANCIA() { }

        [DataMember]
        public string XID_DOCUMENTO_DISCREPANCIA { get; set; }

        [DataMember]
        public string XID_TIPO_DOCU_DISCREPANCIA { get; set; }

        [DataMember]
        public string XID_TIPO_DOCUMENTO_DS { get; set; }

        [DataMember]
        public string XID_OFICIO_REFERENCIA { get; set; }

        [DataMember]
        public string XID_DISCREPANCIA { get; set; }

        [DataMember]
        public string XID_INSPECCION { get; set; }

        [DataMember]
        public string XID_ACTIVIDAD_DS { get; set; }

        [DataMember]
        public string XID_TIPO_ACTIVIDAD_DS { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XFEC_DOCUMENTO { get; set; }

        [DataMember]
        public string XFEC_EXTENSION { get; set; }

        [DataMember]
        public string DES_TIP_DOC_DISCREP { get; set; }

        [DataMember]
        public string DES_TIP_DOCU_DS { get; set; }

        [DataMember]
        public string XNRO_DOC { get; set; }

        [DataMember]
        public string XORDEN { get; set; }

        [DataMember]
        public int VALIDADISCREP { get; set; }

        [DataMember]
        public string XNUMERO_OFICIO { get; set; }

        [DataMember]
        public string XFECHA_OFICIO { get; set; }

        [DataMember]
        public string XINSPECCION_BASE { get; set; }

        [DataMember]
        public string DES_TIPO_INSP { get; set; }

        [DataMember]
        public string XFEC_VENCIMIENTO { get; set; }

    }
}
