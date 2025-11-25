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
    public class BEReporteLicenciaHabilitacion
    {
        [DataMember]
        [Display(Name="Razon Social:")]
        public List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica { get; set; }

        [DataMember]
        [Display(Name = "Mes de Operacion:")]
        public List<T_MAE_MES> l_T_Mae_Mes { get; set; }

        [DataMember]
        [Display(Name = "Año de Operacion:")]
        public List<T_MAE_ANO> l_T_Mae_Ano { get; set; }

        [DataMember]
        [Display(Name = "Modelo de Aeronave:")]
        public List<T_MAE_TIPO_AERONAVE_MODELO> l_T_Mae_Tipo_Aeronave_Modelo { get; set; }

        [DataMember]
        [Display(Name = "Tipo de Funcion:")]
        public List<T_MAE_FUNCION> l_T_Mae_Funcion { get; set; }


    }
}
