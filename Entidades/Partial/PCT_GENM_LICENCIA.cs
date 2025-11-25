using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_LICENCIA
    {
        [DataMember]
        public string XID_LICENCIA { get; set; }

        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string XID_TIPO_RESTRICCION { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_ESTADO_CARD { get; set; }
        
        [DataMember]
        public string XID_ACC_EXTRANJERA { get; set; }    

        [DataMember]
        public string XID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        public string NOMBRE { get; set; }

        [DataMember]
        public string TITULO { get; set; }

        [DataMember]
        public string TIPO_LICENCIA { get; set; }

        [DataMember]
        public string TIPO_RESTRICCION { get; set; }

        [DataMember]
        public string XFECHA_SUSPENCION { get; set; }

        [DataMember]
        public string XFECHA_EXPEDICION { get; set; }

        [DataMember]
        public string XFLG_SUSPENCION { get; set; }

        [DataMember]
        public string DESCRIPCION_ACC_EXTRANJERA { get; set; }

        [DataMember]
        public string ESTADO_CARD { get; set; }

        [DataMember]
        public bool FLG_VENCIMIENTO_APTOMEDICO { get; set; }

        [DataMember]
        public bool FLG_ACU_HORA { get; set; }

        public List<T_MAE_TIPO_CLASE> l_MAE_TIPO_CLASE { get; set; }

        public List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA { get; set; }

        public List<T_GENM_HABILITACION_LIC> l_GENM_HABILITACION_LIC { get; set; }

        public List<T_GENM_EVALUACION_HABILITACION> l_GENM_EVALUACION_HAB { get; set; }

        public bool INGLES { get; set; }

        public bool EL_INTERESADO { get; set; }

        public int ID_TIPO_CLASE { get; set; }

        public bool FLG_PER_TIERRA { get; set; }

        public bool FLG_PERIODO_VENCIMIENTO { get; set; }

        public int PERIODO_VENCIMIENTO { get; set; }

        [DataMember]
        public string XID_TIPO_FUNCION { get; set; }

        [DataMember]
        public string DESCRIPCION_ESPANOL { get; set; }

        [DataMember]
        public string DESC_TIPO_FUNCION { get; set; }

        [DataMember]
        public string XFEC_VENCIMIENTO { get; set; }
        [DataMember]
        public string XFEC_PRORROGA { get; set; }

        [DataMember]
        [Display(Name = "Tipo Licencia")]
        public List<int> l_T_Mae_Tipo_Licencia_Id { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_LICENCIA> l_T_MAE_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string DESC_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string DESCRIPCION_INGLES { get; set; }
    }
}
