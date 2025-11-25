using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_SUSPENSION_PV_DS
    {
        public T_GENM_SUSPENSION_PV_DS() { }
        
        [DataMember]
        public string XID_SUSPENSION_PV_DS { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_GIRO { get; set; }

        [DataMember]
        public string XID_HABILITACION { get; set; }

        [DataMember]
        public string XID_PLAN_VIGILANCIA_DS { get; set; }

        [DataMember]
        public string XID_TIPO_DOCUMENTO_BAJA { get; set; }

        [DataMember]
        public string XFECHA_SUSPENSION { get; set; }

        [DataMember]
        public string FLG_RESULT { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> T_GENM_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public List<T_GENM_PLAN_VIGILANCIA_DS> T_GENM_PLAN_VIGILANCIA_DS { get; set; }

        [DataMember]
        public List<T_GENM_GIRO> T_GENM_GIRO { get; set; }

        [DataMember]
        public List<T_GENM_HABILITACION> T_GENM_HABILITACION { get; set; }

        [DataMember]
        public string XRAZONSOCIAL { get; set; }

        [DataMember]
        public string DESCRIPCION_GIRO { get; set; }

        [DataMember]
        public string DESCRIPCION_HABILITACION { get; set; }

        [DataMember]
        public string XID_INSPECTOR { get; set; }

        [DataMember]
        public string DES_ANO { get; set; }

        [DataMember]
        public string DESCRIPCION_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public bool FLG_SUSPENSION { get; set; }

        [DataMember]
        public string HIDE_SUSPENSION { get; set; }

        [DataMember]
        public int MES { get; set; }
           

    }
}
