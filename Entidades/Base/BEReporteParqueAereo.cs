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
    public class BEReporteParqueAereo
    {
        [DataMember]
        [Display(Name = "Razón Social :")]
        public List<T_GENM_PERSONA_JURIDICA> T_Genm_Persona_Juridica { get; set; }

        [DataMember]
        public List<int> l_T_Genm_Persona_Juridica_Id { get; set; }

        [DataMember]
        [Display(Name = "Matricula :")]
        public string MATRICULA { get; set; }

        [DataMember]
        [Display(Name = "Tipo Aeronave")]
        public List<T_MAE_TIPO_AERONAVE_PA> T_Mae_Tipo_Aeronave_pa { get; set; }

        [DataMember]
        public List<int> l_T_Mae_Tipo_Aeronave_Id { get; set; }

        [DataMember]
        [Display(Name = "Tipo Servicio Aeronave")]
        public List<T_MAE_TIPO_SERVICIO_PA> T_Mae_Tipo_Servicio_pa { get; set; }

        [DataMember]
        public List<int> l_T_Mae_Tipo_Servicio_Id { get; set; }

        [DataMember]
        [Display(Name = "Estado Aeronave")]
        public List<T_MAE_SITUACION_AERONAVE_PA> T_Mae_Situacion_Aeronave_pa { get; set; }

        [DataMember]
        public List<int> l_T_Mae_Situacion_Aeronave_Id { get; set; }

        [DataMember]
        [Display(Name = "Tipo Matricula")]
        public List<T_MAE_TIPO_PARQUE_AEREO> T_Mae_Tipo_Matricula_pa { get; set; }

        [DataMember]
        public List<int> l_T_Mae_Tipo_Matricula_Id { get; set; }

        [DataMember]
        [Display(Name = "Mes")]
        public List<T_MAE_MES> T_Mae_Mes { get; set; }

        [DataMember]
        public int l_T_Mae_Mes_Id { get; set; }

        [DataMember]
        [Display(Name = "Año:")]
        public List<T_MAE_ANO> T_Mae_Ano { get; set; }

        [DataMember]
        public int l_T_Mae_Ano_Id { get; set; }

        [DataMember]
        public string XANO { get; set; }

        [DataMember]
        public string XMES { get; set; }
                
    }
}
