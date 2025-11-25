using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public partial class T_GENM_CERTIFICACION_OFICIALES
    {
        //public T_GENM_CERTIFICACION_OFICIALES()
        //{
        //    List_Certi_Ofi_Personal_Seg = new List<T_GEND_CERTI_OFI_PERSONAL_SEG>();
        //    List_Certi_Ofi_Hab_EPT = new List<T_GEND_CERTI_OFI_HAB_EPT>();
        //}
        
        [DataMember]
        public string XID_CERTIFICACION_OFICIALES { get; set; }
        
        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo RAP es obligatorio.")]
        public string XID_RAP_CERTI_OFI { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Ciudad es obligatorio.")]
        public string XID_CIUDAD { get; set; }

        [DataMember]
        public string XID_ESTADO_CERTI_OFI { get; set; }

        //[DataMember]
        //public string URL_CERTIFICACION_OFICIALES { get; set; }

        [DataMember]
        public string DESC_ESTADO_CERTI_OFI { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        public string XFECHA_EXPEDICION { get; set; }

        [DataMember]
        public string XFECHA_VENCIMIENTO { get; set; }

        [DataMember]
        public string DESC_RAP_CERTI_OFI { get; set; }
        
        [DataMember]
        public int XID_HABILITACION_EPT { get; set; }

        [DataMember]
        public string XFECHA_EXPEDICION_DESDE { get; set; }

        [DataMember]
        public string XFECHA_EXPEDICION_HASTA { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string DESC_CIUDAD { get; set; }

        [DataMember]
        public string XFEC_REG { get; set; }

        [DataMember]
        public string XFEC_ACT { get; set; }

        [DataMember]
        public string DESC_ANO { get; set; }

        [DataMember]
        public string DESC_MES { get; set; }

        [DataMember]
        [EnsureOneElement(ErrorMessage = "El campo Habilitación EPT es obligatorio.")]
        public List<string> XIDS_HABILITACION_EPT { get; set; }

        [DataMember]
        [EnsureOneElement(ErrorMessage = "El campo Personal de Seguridad es obligatorio.")]
        public List<T_GEND_CERTI_OFI_PERSONAL_SEG> List_Certi_Ofi_Personal_Seg { get; set; }

        [DataMember]
        public List<T_GEND_CERTI_OFI_HAB_EPT> List_Certi_Ofi_Hab_EPT { get; set; }

        #region T_GEND_CERTI_OFI_PERSONAL_SEG
        [DataMember]
        public string XID_CERTI_OFI_PERSONAL_SEG { get; set; }

        [DataMember]
        public int ID_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        public string APELLIDO_PATERNO { get; set; }

        [DataMember]
        public string APELLIDO_MATERNO { get; set; }

        [DataMember]
        public string NOMBRES { get; set; }

        [DataMember]
        public string URL_ADJUNTO_CERTI_OFI { get; set; }

        [DataMember]
        public HttpPostedFileBase XURL_ADJUNTO_CERTI_OFI { get; set; }

        [DataMember]
        public bool FLG_RENOVACION {  get; set; }
        #endregion
    }
}
