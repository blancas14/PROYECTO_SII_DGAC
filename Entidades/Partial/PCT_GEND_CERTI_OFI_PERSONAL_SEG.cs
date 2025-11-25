using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Xml.Serialization;

namespace Entidades
{
    public partial class T_GEND_CERTI_OFI_PERSONAL_SEG
    {
        [DataMember]
        [Encryption("ID_CERTI_OFI_PERSONAL_SEG")]
        public string XID_CERTI_OFI_PERSONAL_SEG { get; set; }
        
        [DataMember]
        [Encryption("ID_CERTIFICACION_OFICIALES")]
        public string XID_CERTIFICACION_OFICIALES { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }
        
        [DataMember]
        public string DESC_TIPO_DOCUMENTO { get; set; }
        
        [DataMember]
        [XmlIgnore]
        public HttpPostedFileBase XURL_ADJUNTO_CERTI_OFI { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        //[DataMember]
        //public string XFECHA_EXPEDICION { get; set; }

        //[DataMember]
        //public string XFECHA_VENCIMIENTO { get; set; }

        [DataMember]
        public string COD_CERTIFICACION_OFICIALES { get; set; }

        [DataMember]
        public string XFEC_ACT { get; set; }

        //[DataMember]
        //public string USUARIO { get; set; }

        [DataMember]
        public bool FLG_VIGENTE { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string XFLG_RENOVACION
        {
            get { return this.FLG_RENOVACION ? "1" : "0"; }
            set { this.FLG_RENOVACION = DataUtil.StringToBool(value); }
        }
    }
}
