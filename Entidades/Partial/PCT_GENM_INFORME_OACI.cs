using System.Runtime.Serialization;
using System.Web;

namespace Entidades
{
    public partial class T_GENM_INFORME_OACI
    {
        public T_GENM_INFORME_OACI()
        {
        }

        [DataMember]
        public string XID_INFORME_OACI { get; set; }

        [DataMember]
        public string XID_PERSONA_NATURAL { get; set; }

        [DataMember]
        public string XID_DIRECCION_MTC_RRHH { get; set; }

        [DataMember]
        public string XID_COORDINACION_TECNICA_RRHH { get; set; }

        [DataMember]
        public string XID_ANO { get; set; }

        [DataMember]
        public string DESC_ANIO { get; set; }

        [DataMember]
        public string DESC_MES { get; set; }

        [DataMember]
        public string XID_TRABAJADOR { get; set; }

        public HttpPostedFileBase[] file_archivo { get; set; }

        [DataMember]
        public bool FLG_INFORME { get; set; }

        [DataMember]
        public string NOMBRES { get; set; }

        [DataMember]
        public string APELLIDO_PATERNO { get; set; }

        [DataMember]
        public string APELLIDO_MATERNO { get; set; }

        [DataMember]
        public string LOGIN { get; set; }

        [DataMember]
        public string ARCHIVO_FOTO { get; set; }

        [DataMember]
        public string DESC_FECHA { get; set; }

        [DataMember]
        public int ID_ARCHIVO { get; set; }

        [DataMember]
        public bool FLG_HABILITAR { get; set; }

        [DataMember]
        public bool FLG_USUARIO { get; set; }

        [DataMember]
        public bool FLG_META_CT { get; set; }

        [DataMember]
        public bool FLG_META_DL { get; set; }

        [DataMember]
        public bool FLG_META_USER { get; set; }

        [DataMember]
        public int ANIO_MES_INF { get; set; }

        [DataMember]
        public string XID_CARGO_DGAC { get; set; }

        [DataMember]
        public string DESC_CARGO_DGAC { get; set; }

        [DataMember]
        public string XFECHA_INFORME_INICIO { get; set; }

        [DataMember]
        public string XFECHA_INFORME_FINAL { get; set; }

        [DataMember]
        public int ID_PERFIL_INFORME_OACI { get; set; }

        [DataMember]
        public string PERFIL_INFORME_OACI { get; set; }

        [DataMember]
        public bool FLG_ENVIADO { get; set; }

        [DataMember]
        public bool FLG_PROPIETARIO { get; set; }
    }
}
