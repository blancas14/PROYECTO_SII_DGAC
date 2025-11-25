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
    public class BEReporteJiac
    {
        #region MANEJO DE LISTAS
        [DataMember]
        [Display(Name = "Tipo de Infractor")]
        public List<T_MAE_TIPO_INFRACTOR> l_Mae_tipo_Infractor { get; set; }

        [DataMember]
        [Display(Name = "Descripcion del Infractor")]
        public List<T_MAE_INFRACTOR> l_Mae_Infractor { get; set; }

        [DataMember]
        [Display(Name = "Palabras Clave")]
        public List<T_MAE_TIPO_INFRACCION> l_T_Mae_Tipo_Infraccion { get; set; }

        public List<T_MAE_RUTA_INFRACCION> l_Mae_Unidad_Organica { get; set; }

        public List<T_MAE_UNIDAD_ACCION> l_MaeUnidad_Accion { get; set; }

        public List<T_MAE_TIPO_TRAMITE> l_Mae_Tramite_Mesa { get; set; }

        public List<T_MAE_ANO> lMae_Ano { get; set; }

        #endregion
        

        #region CANPOS UTILIZADOS

        [DataMember]
        public DateTime FEC_HECHO_INI { get; set; }

        [DataMember]
        public DateTime FEC_HECHO_FIN { get; set; }

        [DataMember]
        public DateTime FEC_HECHO_INI_ORIGEN_SOME { get; set; }

        [DataMember]
        public DateTime FEC_HECHO_FIN_ORIGEN_SOME { get; set; }

        [DataMember]
        public string NUM_DOC_TRAMITE { get; set; }

        [DataMember]
        public string NUM_DOC_EXPEDIENTE { get; set; }

        [DataMember]
        public string XANO_TRAMITE { get; set; }

        [DataMember]
        public string XANO_EXPEDIENTE { get; set; }

        #endregion


    }
}
