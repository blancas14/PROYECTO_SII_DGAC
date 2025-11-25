using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ACTIVIDAD_OACI
    {
        public T_GEND_ACTIVIDAD_OACI() { }

        [DataMember]
        public string XID_ACTIVIDAD_OACI { get; set; }

        [DataMember]
        public string XID_INFORME_OACI { get; set; }

        [DataMember]
        public string XID_META_OACI { get; set; }

        [DataMember]
        public string DESC_ESTADO { get; set; }

        [DataMember]
        public string XFECHA_PROGRAMA { get; set; }

        [DataMember]
        public string XFECHA_CUMPLE { get; set; }

        [DataMember]
        public bool FLG_MODIFICAR { get; set; }

        [DataMember]
        public bool FLG_PROCESO { get; set; }

        [DataMember]
        public string XFECHA_INICIO { get; set; }

        [DataMember]
        public string XFECHA_FIN { get; set; }

        [DataMember]
        public string NOMBRE_DIFICULTAD { get; set; }

        [DataMember]
        public int ID_ESTADO_SEGUIMIENTO { get; set; }

        [DataMember]
        public int ID_OTRA_DIFICULTAD { get; set; }

        [DataMember]
        public int ID_SEGUIMIENTO { get; set; }

        [DataMember]
        public int ID_PROPIETARIO { get; set; }

        [DataMember]
        public string XFECHA_META_INICIO { get; set; }

        [DataMember]
        public string XFECHA_META_FIN { get; set; }

        [DataMember]
        public List<T_GENM_TRABAJADOR> l_T_GENM_TRABAJADOR { get; set; }

        [DataMember]
        public int ANIO_MES_META { get; set; }

        [DataMember]
        public string FLG_COORDINADOR { get; set; }

        [DataMember]
        public string FLG_DIRECTOR { get; set; }
    }
}
