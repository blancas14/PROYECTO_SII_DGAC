using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_EVALUACION_SMS
    {
        public T_GENM_EVALUACION_SMS() { }

        [DataMember]
        public string XID_EVALUACION_SMS { get; set; }

        [DataMember]
        [Display(Name = "Coordinación Técnica")]
        public string XID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        [Display(Name = "Empresa")]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public List<T_GENM_COORDINACION_TECNICA> l_T_GENM_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA { get; set; }

        [DataMember]
        [Display(Name = "Evaluador(es)")]
        public List<string> l_T_Genm_Inspector_Id { get; set; }

        [DataMember]
        public T_GENM_LISTA_VERIFICACION_DSA o_T_GENM_LISTA_VERIFICACION_DSA { get; set; }

        [DataMember]
        public List<T_GENM_CONTENIDO_LISTA_DSA> l_T_GENM_CONTENIDO_LISTA_DSA { get; set; }

        [DataMember]
        public List<T_GEND_LISTA_ASOCIADA_DSA> l_T_GEND_LISTA_ASOCIADA_DSA { get; set; }

        [DataMember]
        public List<T_GENM_DATOS_LISTA_DSA> l_T_GENM_DATOS_LISTA_DSA { get; set; }

        [DataMember]
        public List<T_MAE_BUSQUEDA_LV> l_T_MAE_BUSQUEDA_LV { get; set; }

        [DataMember]
        public List<T_GENM_ORIENTACION_LV> l_T_GENM_ORIENTACION_LV { get; set; }

    }
}
