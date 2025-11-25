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
    public partial class T_GENM_ARCHIVO_EXTRANET
    {
        public T_GENM_ARCHIVO_EXTRANET()
        {
        }

        [DataMember]
        public string XID_ARCHIVO_EXTRANET { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_USUARIO { get; set; }

        [DataMember]
        [Display(Name = "Empresa:")]
        public List<T_GENM_PERSONA_JURIDICA> T_Genm_Persona_Jurica { get; set; }


        [DataMember]        
        public List<T_GENM_USUARIO> T_Genm_Usuario { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_NATURAL> T_Genm_Persona_Natural { get; set; }
        
        [DataMember]
        [Display(Name = "Contacto:")]
        public List<string> XUSUARIO { get; set; }

        [DataMember]
        public string TIPO_ARCHIVO { get; set; }

        [DataMember]
        public int ID_TIPO_ARCHIVO_EXTRANET { get; set; }

        [DataMember]
        public string ARCHIVO { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [Display(Name = "Tipo Archivo:")]
        public List<T_MAE_TIPO_ARCHIVO_EXTRANET> l_Mae_Tipo_Archivo { get; set; }

        public List<T_MAE_TIPO_ARCHIVO_EXTRANET> l_Mae_Tipo_Archivo_Cab { get; set; }

        public List<T_MAE_TIPO_ARCHIVO_EXTRANET> l_Mae_Ano_Archivo { get; set; }

        public List<T_GENM_ARCHIVO_EXTRANET> l_Genm_Archivo { get; set; }

        [DataMember]
        public int ID_DET_ARCHIVO_EXTRANET { get; set; }

        [DataMember]
        public string XID_DET_ARCHIVO_EXTRANET { get; set; }

        [DataMember]
        public string RUTA { get; set; }

        [DataMember]
        public bool FLG_USUARIO { get; set; }

        [DataMember]
        public string XFECHA_REGISTRO { get; set; }

        [DataMember]
        public string XID_TIPO_ARCHIVO_EXTRANET { get; set; }

        [DataMember]
        public int ID_TIPO_ARCHIVO_ORIGEN { get; set; }
        
        [DataMember]
        [Display(Name = "Año:")]
        public List<T_MAE_ANO> l_Mae_Ano { get; set; }

        [DataMember]
        public string XID_ANO { get; set; }

        [DataMember]
        public string DESCRIPCION_ANO { get; set; }

        [DataMember]
        public int ID_ANO { get; set; }

        [DataMember]
        [Display(Name = "Giro:")]
        public List<T_GENM_GIRO> T_Genm_Giro { get; set; }

        [DataMember]
        public string XID_GIRO { get; set; }

        [DataMember]
        [Display(Name = "Empresa:")]
        public List<string> XPERSONA_JURIDICA { get; set; }

        [DataMember]
        public int ID_GIRO { get; set; }

        public HttpPostedFileBase[] file_solicitud { get; set; }

        [DataMember]
        public string NOMBRE_TIPO_ARCHIVO { get; set; }

        [DataMember]
        public string NOMBRE_EMPRESA { get; set; }

        [DataMember]
        public string NOMBRE_USUARIO { get; set; }

        [DataMember]
        public string XID_OFICIO_INSPECCION_PS { get; set; }

        [DataMember]
        [Display(Name = "Empresa:")]
        public List<string> X_PERSONA_JURIDICA { get; set; }
        
    }
}
