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
    public partial class T_GENM_DATOS_AVES_NO
    {
        [DataMember]
        public int ID_DATOS_AVES_NO { get; set; }

        [DataMember]
        public int ID_SUCESO_NO { get; set; }

        [DataMember]
        [Display(Name = "Especie")]
        public int ID_ESPECIE_AVE { get; set; }

        [DataMember]
        [Display(Name = "Nombre común o características")]
        public string DESCRIPCION_AVE { get; set; }

        [DataMember]
        [Display(Name = "Tamaño")]
        public int ID_TAMANO_AVE { get; set; }

        [DataMember]
        [Display(Name = "Observadas")]
        public int ID_AVE_OBSERVADA { get; set; }

        [DataMember]
        [Display(Name = "Golpeadas")]
        public int ID_AVE_GOLPEADA { get; set; }

        [DataMember]
        [Display(Name = "Golpeadas")]
        public int ID_ZONA_GOLPEADA { get; set; }

        [DataMember]
        [Display(Name = "Dañadas")]
        public int ID_ZONA_DANADA { get; set; }

        [DataMember]
        [Display(Name = "Consecuencia")]
        public int ID_CONSECUENCIA_VUELO { get; set; }
          
        [DataMember]
        public List<T_MAE_TAMANO_AVE> T_MAE_TAMANO_AVE { get; set; }

        [DataMember]
        public List<T_MAE_AVE_OBSERVADA> T_MAE_AVE_OBSERVADA { get; set; }

        [DataMember]
        public List<T_MAE_AVE_GOLPEADA> T_MAE_AVE_GOLPEADA { get; set; }

        [DataMember]
        public List<T_MAE_ZONA_AFECTADA> T_MAE_ZONA_GOLPEADA { get; set; }

        [DataMember]
        public List<T_MAE_ZONA_AFECTADA> T_MAE_ZONA_DANADA { get; set; }

        [DataMember]
        public List<T_MAE_CONSECUENCIA_VUELO> T_MAE_CONSECUENCIA_VUELO { get; set; }

        [DataMember]
        public List<T_MAE_SITUACION_AVE> T_MAE_SITUACION_AVE { get; set; }

        [DataMember]
        public List<T_MAE_ESPECIE_AVE> T_MAE_ESPECIE_AVE { get; set; }

    }

}
