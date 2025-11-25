using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;


namespace Entidades
{
    public partial class T_GENM_TIPO_INSPECTOR_EMP_DS
    {
        public T_GENM_TIPO_INSPECTOR_EMP_DS() { }

        [DataMember]
        public string XTIPO_INSPECTOR_EMP_DS { get; set; }

        [DataMember]
        public string XPERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XTIPO_INSPECTOR_DS { get; set; }

        [DataMember]
        public string XINSPECTOR { get; set; }

        [DataMember]
        public string XRAZONSOCIAL { get; set; }

        [DataMember]
        public string XNOMBREINSPECTOR { get; set; }

        [DataMember]
        public string XTIPOINSPECTOR { get; set; }

        [DataMember]
        public string XFECHA_INICIO { get; set; }

        [DataMember]
        public string XFECHA_FIN { get; set; }

        [DataMember]
        public string XDESCOORD { get; set; }

        [DataMember]
        public string XID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public string DESCRIPCION_CORTA { get; set; }

        [DataMember]
        public string XDEPARTAMENTO { get; set; }
        [DataMember]
        public string XPROVINCIA { get; set; }

        [DataMember]
        public List<T_GENM_INSPECTOR> l_T_GENM_INSPECTOR { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> T_GENM_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public List<T_GENM_GIRO> T_GENM_GIRO { get; set; }

        public List<string> XIDGIRO { get; set; }

        [DataMember]
        public string XID_MES { get; set; }
        [DataMember]
        public string XID_ANIO { get; set; }
        [DataMember]
        public string XID_GIRO { get; set; }
        [DataMember]
        public string XID_HABILITACION { get; set; }
        [DataMember]
        public string XID_CIUDAD { get; set; }

        [DataMember]
        public string DESCRIPCION_GIRO { get; set; }

        [DataMember]
        public string FLG_RESULT { get; set; }

        [DataMember]
        public string XID_TIPO_INSPECTOR { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public string FLG_ANIO { get; set; }

        [DataMember]
        public List<T_MAE_ANO> l_T_MAE_ANO { get; set; }

        [DataMember]
        public bool FLG_VIEW { get; set; }

        [DataMember]
        public string NOMBRE_INSPECTOR { get; set; }

        [DataMember]
        public int ID_USUARIO { get; set; }

        [DataMember]
        public string DESC_HABILITACION { get; set; }


    }
}
