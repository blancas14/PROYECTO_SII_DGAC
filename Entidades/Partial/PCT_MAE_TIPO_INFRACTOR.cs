using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_INFRACTOR
    {
        public T_MAE_TIPO_INFRACTOR()
        { }

        [DataMember]
        [Display(Name = "Tipo de Infractor:")]
        public string XID_TIPO_INFRACTOR { get; set; }

        [DataMember]
        [Display(Name = "Tipo de Solicitante:")]
        public string XID_TIPO_SOLICITANTE { get; set; }

        [DataMember]
        public string DESCRIPCION_ESTADO { get; set; }

        #region Busqueda

        [DataMember]
        [Display(Name = "Tipo de Documento")]
        [Required]
        public int ID_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        [Display(Name = "Empresa")]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        [Display(Name = "Función")]
        public int ID_TIPO_FUNCION { get; set; }

        #endregion

        #region Listas

        public List<T_MAE_TIPO_DOCUMENTO> l_MAE_TIPO_DOCUMENTO { get; set; }

        public List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA { get; set; }

        public List<T_MAE_TIPO_FUNCION> l_MAE_TIPO_FUNCION { get; set; }

        #endregion
    }
}
