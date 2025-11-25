using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_SOLICITUD_RPAS 
    {
        public T_GEND_SOLICITUD_RPAS() { }

        [DataMember]
        public string XID_SOLICITUD_RPAS { get; set; }
        [DataMember]
        public string XCONT_SOLICITUD { get; set; }
        [DataMember]
        public string DESC_TIPO_SOLICITUD { get; set; }
        [DataMember]
        public string DESC_TIPO_DOCUMENTO { get; set; }
        [DataMember]
        public string DESC_TIPO_ACTIVIDAD { get; set; }
        [DataMember]
        public string DESC_ESTADO { get; set; }
        [DataMember]
        public string COLOR_ESTADO { get; set; }
        [DataMember]
        public string TOKEN { get; set; }
        [DataMember]
        public string id { get; set; }
        [DataMember]
        public string title { get; set; }
        [DataMember]
        public string start { get; set; }
        [DataMember]
        public string end { get; set; }
        [DataMember]
        public string color { get; set; }
        [DataMember]
        public string data_toogle { get; set; }
        [DataMember]
        public string DESC_ANO { get; set; }
        [DataMember]
        public string ID_MES { get; set; }
        [DataMember]
        public List<BEEvent> lVersiones { get; set; }
        [DataMember]
        public string CORREO { get; set; }
        [DataMember]
        public List<T_GENM_DOCUMENTACION_RPAS> L_Documentacion { get; set; }
        [DataMember]
        public string XID_ESTADO_SOLICITUD { get; set; }
        [DataMember]
        public int ID_INFORME_LISTA_EVA_RPAS { get; set; }
        [DataMember]
        public string XID_SOLICITUD_RPAS_FIN { get; set; }
        [DataMember]
        public string XID_TRABAJADOR { get; set; }
        [DataMember]
        public T_GENM_INFORME_LISTA_EVA_RPAS o_INFORME_LISTA_EVA_RPAS { get; set; }
        [DataMember]
        public string DESC_DOC { get; set; }
        [DataMember]
        public string DIRECCION_SOLICITANTE { get; set; }
        [DataMember]
        public string FULL_NAME_REP { get; set; }
        [DataMember]
        public string DESC_DOC_REP { get; set; }
        [DataMember]
        public string NUM_DOC_REP { get; set; }
        [DataMember]
        public string MARCA { get; set; }
        [DataMember]
        public string MODELO { get; set; }
        [DataMember]
        public string NUMERO_SERIE { get; set; }
        [DataMember]
        public string DESC_PAIS_FAB { get; set; }
        [DataMember]
        public int ID_OFICIO_EVA_RPAS { get; set; }
        [DataMember]
        public T_GENM_OFICIO_EVA_RPAS o_OFICIO_EVA_RPAS { get; set; }
        [DataMember]
        public List<T_MAE_ESTADO_SOLICITUD_RPAS> l_estado { get; set; }
        [DataMember]
        public T_GENM_NOTIF_SOL_RPAS objNotificacion { get; set; }


        [DataMember]
        public string DESC_INFORME { get; set; }
        [DataMember]
        public string DESC_ANIO_INF { get; set; }
        [DataMember]
        public DateTime? FEC_APROBADO_LISTA { get; set; }
        [DataMember]
        public bool FLG_SATISFACTORIO { get; set; }
        [DataMember]
        public string OBS_INFORME { get; set; }
        [DataMember]
        public string DESC_OFICIO { get; set; }
        [DataMember]
        public string DESC_ANIO_OFI { get; set; }
        [DataMember]
        public DateTime? FEC_EMISON_OFICIO { get; set; }
    }
}
