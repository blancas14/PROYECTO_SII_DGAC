using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_INSPECCION_MEDICO
    {
        public T_GENM_INSPECCION_MEDICO() { }

        [DataMember]
        public string XID_INSPECCION_MEDICO { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_GIRO { get; set; }

        [DataMember]
        public string XID_AERODROMO { get; set; }

        [DataMember]
        public string XID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public string XID_PROGRAMACION_MEDICO { get; set; }

        [DataMember]
        public string XID_PLAN_MEDICO { get; set; }

        [DataMember]
        public string XID_LISTA_VERIFICACION_DSA { get; set; }

        [DataMember]
        public T_GEND_RESPONSABLE_INSP_MEDICO o_GEND_RESPONSABLE_INSPECCION { get; set; }

        [DataMember]
        public T_GEND_FIRMA_INSP_MEDICO o_T_GEND_FIRMA_INSP_MEDICO { get; set; }

        [DataMember]
        public T_GENM_PROGRAMACION_MEDICO o_T_GENM_PROGRAMACION_MEDICO { get; set; }

        [DataMember]
        public T_GENM_LISTA_VERIFICACION_DSA o_T_GENM_LISTA_VERIFICACION_DSA { get; set; }

        [DataMember]
        public List<T_GENM_CONTENIDO_LISTA_DSA> l_T_GENM_CONTENIDO_LISTA_DSA { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_LUGAR_DS> T_MAE_TIPO_LUGAR_DS { get; set; }

        [DataMember]
        public List<T_GENM_DEPARTAMENTO> T_GENM_DEPARTAMENTO { get; set; }

        [DataMember]
        public List<T_MAE_AERODROMO> T_MAE_AERODROMO { get; set; }

        [DataMember]
        public List<T_GENM_HELIPUERTO> T_GENM_HELIPUERTO { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_DOCUMENTO> T_MAE_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public List<T_MAE_RESULTADO_LISTA_DSA> l_MAE_RESULTADO_LISTA_DSA { get; set; }

        [DataMember]
        public List<T_GENM_PROVINCIA> T_GENM_PROVINCIA { get; set; }

        [DataMember]
        public List<T_GENM_DISTRITO> T_GENM_DISTRITO { get; set; }

        [DataMember]
        public List<T_GEND_LISTA_ASOCIADA_DSA> l_T_GEND_LISTA_ASOCIADA_DSA { get; set; }

        [DataMember]
        public List<T_GENM_DATOS_LISTA_DSA> l_T_GENM_DATOS_LISTA_DSA { get; set; }

        [DataMember]
        public List<T_GEND_FIRMA_INSP_LISTA_MED> l_GEND_FIRMA_INSP_LISTA_DSA { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_NATURAL> l_T_GENM_PERSONA_NATURAL { get; set; }

        [DataMember]
        public T_GENM_DOC_DISC_MEDICO o_T_GENM_DOC_DISC_MEDICO { get; set; }

        [DataMember]
        [Display(Name = "Lugar Inicio")]
        public int ID_AERODROMO_INICIO { get; set; }
        
        [DataMember]
        [Display(Name = "Lugar Inicio")]
        public int ID_HELIPUERTO_INICIO { get; set; }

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
        public bool FLG_INSPECCION_LISTA { get; set; }

        [DataMember]
        public bool FLG_OFICIO { get; set; }

        [DataMember]
        public bool FLG_HAB_DISCREPANCIA { get; set; }

        [DataMember]
        public bool FLG_FIRMA_LISTA { get; set; }

        [DataMember]
        public string XID_OFICIO_MEDICO { get; set; }

        [DataMember]
        public DateTime FECHA_INSP { get; set; }

        [DataMember]
        public string DESC_ANO { get; set; }

        [DataMember]
        public int ID_MES { get; set; }

        [DataMember]
        public int ROWN { get; set; }

        [DataMember]
        public string DESC_MES { get; set; }

        [DataMember]
        public string DESC_GIRO { get; set; }

        [DataMember]
        public string DESC_HABILITACION { get; set; }

        [DataMember]
        public string DESC_TIPO_INSPECCION { get; set; }

        [DataMember]
        public string ESTADO_ISNPECCION { get; set; }

        [DataMember]
        public string DESC_AERODROMO { get; set; }

        [DataMember]
        public string DESC_CIUDAD { get; set; }

        [DataMember]
        public string OACI { get; set; }

        [DataMember]
        public string OBSERVACION_DISC { get; set; }

        [DataMember]
        public string FECHA_VENCIMIENTO { get; set; }

        [DataMember]
        public string NUMERO_OFICIO { get; set; }

        [DataMember]
        public string FECHA_OFICIO { get; set; }

        [DataMember]
        public string DESC_TIPO_ACTIVIDAD { get; set; }

        [DataMember]
        public string DESC_ESTADO_DISCREPANCIA { get; set; }

        [DataMember]
        public string DES_FECHA_INSPECCION { get; set; }
    }
}
