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
    public class BEReportePersonaJuridica
    {
        [DataMember]
        [Display(Name = "Razón Social")]
        public List<T_GENM_PERSONA_JURIDICA> T_Genm_Persona_Juridica { get; set; }

        [DataMember]
        [Display(Name = "Giro")]
        public List<T_GENM_GIRO> T_Genm_Giro { get; set; }

        [DataMember]
        [Display(Name = "Rap")]
        public List<T_GENM_RAP> T_Genm_Rap { get; set; }

        [DataMember]
        public List<int> l_T_Genm_Persona_Juridica_Id { get; set; }

        [DataMember]
        public List<int> l_T_Genm_Giro_Id { get; set; }

        [DataMember]
        public List<int> l_T_Genm_Rap_Id { get; set; }

        [DataMember]
        public List<T_MAE_ESTADO_AUTO_CERT> l_Estado_Autorizacion { get; set; }
    }
}
