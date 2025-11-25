using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_REPORTE_RAI
    {
        public T_GENM_REPORTE_RAI()
        { }

        [DataMember]
        public string XID_REPORTE_RAI { get; set; }

        [DataMember]
        public string XID_AREA_RESTRICTIVA_RAI { get; set; }

        [DataMember]
        public string XID_PRECATEGORIZACION_RAI { get; set; }

        [DataMember]
        public string XID_TIPO_OCURRENCIA_RAI { get; set; }

        [DataMember]
        public string XID_FASE_VUELO_RAI { get; set; }

        [DataMember]
        public List<T_MAE_AREA_RESTRICTIVA_RAI> l_T_Mae_AereaRestrictiva_Rai {get; set;}

        [DataMember]
        public List<T_MAE_PRECATEGORIZACION_RAI> l_T_Mae_Precategorizacion_Rai { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_OCURRENCIA_RAI> l_T_Mae_TipoOcurrencia_Rai { get; set; }

        [DataMember]
        public List<T_MAE_FASE_VUELO_RAI> l_T_Mae_FaseVuelo_Rai { get; set; }

        [DataMember]
        public string OBSERVACION { get; set; }

        [DataMember]
        public bool FLG_SITUACION { get; set; }

        [DataMember]
        public string STR_FECHA_CARGA { get; set; }

        [DataMember]
        public List<T_GEND_REPORTE_INSPECTOR_RAI> l_GEND_REPORTE_INSPECTOR_RAI { get; set; }

        [DataMember]
        public string RAI_MATRICULA { get; set; }

        [DataMember]
        public string RAI_RAZON_SOCIAL { get; set; }

        [DataMember]
        public bool FLG_OPCION_MATRICULA { get; set; }

        [DataMember]
        public string XID_NOTIFICACION { get; set; }

        [DataMember]
        public bool FLG_RECEPCION { get; set; }


        [DataMember]
        public List<T_GENM_CONTACTO> l_GENM_CONTACTO { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public BEConsultaInfoAeronavePA o_BEConsultaInfoAeronavePA { get; set; }

        [DataMember]
        public string XID_AERONAVE_PA { get; set; }

    }
}
