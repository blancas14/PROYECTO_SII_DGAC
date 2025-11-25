using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public partial class T_GENM_PAC_DS
    {
        public T_GENM_PAC_DS() { }

        [DataMember]
        public string XID_PAC_DS { get; set; }

        [DataMember]
        public string INDICE { get; set; }

        [DataMember]
        public string XID_OFICIO_INSPECCION { get; set; }

        [DataMember]
        public List<T_GENM_DISCREPANCIA> l_Discrepancia { get; set; }

        [DataMember]
        public HttpPostedFileBase[] file_archivo { get; set; }

        [DataMember]
        public T_GEND_DISCREPANCIA_PAC_DS o_T_GEND_DISCREPANCIA_PAC_DS { get; set; }

        [DataMember]
        public List<T_GEND_DISCREPANCIA_PAC_DS> l_T_GEND_DISCREPANCIA_PAC_DS { get; set; }

        [DataMember]
        public T_GEND_REVISION_PAC_DS o_T_GEND_REVISION_PAC_DS { get; set; }

        [DataMember]
        public List<T_GEND_ARCHIVO_PAC_DS> l_T_GEND_ARCHIVO_PAC_DS { get; set; }

        [DataMember]
        public List<T_GEND_REVISION_PAC_DS> l_T_GEND_REVISION_PAC_DS { get; set; }

        [DataMember]
        public int FLG_ENVIAR { get; set; }

        [DataMember]
        public List<T_GENM_OFICIO_INSPECCION> l_T_GENM_OFICIO_INSPECCION { get; set; }

        [DataMember]
        public List<T_MAE_ANO> l_T_MAE_ANO { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public bool FLG_FALTANTE { get; set; }

        [DataMember]
        public string NUM_OFICIO { get; set; }

        [DataMember]
        public List<T_GENM_USUARIO> l_T_GENM_USUARIO_DGAC { get; set; }

        [DataMember]
        public List<T_GENM_USUARIO> l_T_GENM_USUARIO_USER { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public bool FLG_ENVIAR_CORREO { get; set; }
    }
}
