using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PERSONA_JURIDICA
    {
        public T_GENM_PERSONA_JURIDICA()
        {

        }
        [DataMember]
        public string XPERSONAJURIDICA { get; set; }
        [DataMember]
        [Display(Name = "Nº Certificado")]
        public string NUMERO_CERTIFICADO { get; set; }
        [DataMember]
        [Display(Name = "Fase Certificacion")]
        public string FASE_CERTIFICACION { get; set; }
        [DataMember]
        public List<T_GENM_CONTACTO> ListaContacto { get; set; }
        [DataMember]
        public List<T_GENM_AUTORIZACION> ListaAutorizacion { get; set; }
        [DataMember]
        public List<T_GENM_CERTIFICACION> ListaCertificacion { get; set; }
        [DataMember]
        public List<T_GENM_HABILITACION> ListaHabilitacion { get; set; }
        
        [DataMember]
        public string TIPO { get; set; }
        [DataMember]
        public string XTIPO { get; set; }
        [DataMember]
        [Display(Name = "País")]
        public string XPAIS { get; set; }
        
        [DataMember]
        [Display(Name = "País Origen")]
        public string XPAIS_ORIGEN { get; set; }

        [DataMember]
        [Display(Name = "Departamento")]
        public string XDEPARTAMENTO { get; set; }
        [DataMember]
        [Display(Name = "Provincia")]
        public string XPROVINCIA { get; set; }
        [DataMember]
        [Display(Name = "Distrito")]
        public string XDISTRITO { get; set; }
        [DataMember]
        public string XFLG_NACIONALIDAD { get; set; }
        [DataMember]
        public string XTIPO_USUARIO { get; set; }

        [DataMember]
        public int ID_GIRO { get; set; }

        [DataMember]
        public string GIRO { get; set; }

        [DataMember]
        public int ID_DIRECCION_MTC { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
        public bool XFLG_ESTADO { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> T_Genm_Persona_Juridica { get; set; }

        [DataMember]
        public int ID_AERODROMO { get; set; }

        [DataMember]
        public int ID_HABILITACION { get; set; }

        [DataMember]
        public int ID_CIUDAD { get; set; }

        [DataMember]
        public int ID_HELIPUERTO { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_FUNCION> T_Genm_Tipo_Funcion { get; set; }

        public int ID_OLD { get; set; }

        public List<T_MAE_TIPO_AERONAVE_MODELO> l_TIPO_AERONAVE_MODELO { get; set; }

        public List<T_GENM_PERSONAL_AERONAUTICO> l_PERSONAL_AERONAUTICO { get; set; }

        public List<T_MAE_TRIPULACION> l_TIPO_TRIPULACION { get; set; }

        public List<T_MAE_MES> l_MES { get; set; }

        public int ROWNUM { get; set; }

        [DataMember]
        public string XPERSONAJURIDICA_DEPEN { get; set; }

        [DataMember]
        [Display(Name = "Con Ruc?")]
        public bool FLG_RUC { get; set; }

        [DataMember]
        [Display(Name = "Presenta Dependenica?")]
        public bool FLG_DEPENDENCIA { get; set; }

        [DataMember]
        [Display(Name = "Razon Social")]
        public string RAZON_SOCIAL_DEPEN { get; set; }

        [DataMember]
        [Display(Name = "RUC:")]
        public string LBLRUC { get; set; }

        [DataMember]
        public string XID_H_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string COLOR { get; set; }

        [DataMember]
        public string OFICINA { get; set; }

        [DataMember]
        public string ZONA { get; set; }

        /*CARGA OPERACION*/
        [DataMember]
        public List<T_GENM_AERONAVE_PA> l_MATRICULA { get; set; }

        [DataMember]
        public List<T_MAE_AERODROMO> l_AERODROMO { get; set; }

        public string XTIPO_REPORTE { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }
    }
}
