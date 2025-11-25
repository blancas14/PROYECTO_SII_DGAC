using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_EVALUACION_RESULTADO
    {
        [DataMember]
        public int ID_EVALUACION_RESULTADO { get; set; }

        [DataMember]
        public int ID_EVALUACION_COMPLEMENTARIA { get; set; }

        [DataMember]
        [Display(Name = "Lista Verificacion")]
        public int ID_LISTA_VERIFICACION_DSA { get; set; }

        [DataMember]
        [Display(Name = "Dimension")]
        public int ID_DIMENSION_IDE { get; set; }

        [DataMember]
        [Display(Name = "Sub Dimension")]
        public int ID_SUBDIMENSION_IDE { get; set; }

        [DataMember]
        [Display(Name = "Resultado")]
        public int ID_RESULTADO_LISTA_DSA { get; set; }

        [DataMember]
        [Display(Name = "Observación")]
        public string OBSERVACION { get; set; }

        [DataMember]
        public List<T_MAE_DIMENSION_IDE> l_T_MAE_DIMENSION_IDE { get; set; }

        [DataMember]
        public List<T_MAE_SUBDIMENSION_IDE> l_T_MAE_SUBDIMENSION_IDE { get; set; }

        [DataMember]
        public List<T_MAE_RESULTADO_LISTA_DSA> l_T_MAE_RESULTADO_LISTA_DSA { get; set; }

        [DataMember]
        public List<T_GENM_CONTENIDO_LISTA_DSA> l_T_GENM_CONTENIDO_DIMENSION { get; set; }

        [DataMember]
        public List<T_GENM_CONTENIDO_LISTA_DSA> l_T_GENM_CONTENIDO_SUBDIMENSION { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }

    }
}
