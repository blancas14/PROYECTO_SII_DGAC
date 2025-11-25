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
    public partial class T_GENM_DATOS_AMBIENTALES_NO
    {
        [DataMember]
        public int ID_DATOS_AMBIENTALES_NO { get; set; }

        [DataMember]
        public int ID_SUCESO_NO { get; set; }

        [DataMember]
        [Display(Name = "Dirección")]
        public int DIRECCION_AMB { get; set; }

        [DataMember]
        [Display(Name = "Velocidad")]
        public decimal VELOCIDAD_AMB { get; set; }

        [DataMember]
        [Display(Name = "Tipo")]
        public int ID_TIPO_NUBE { get; set; }

        [DataMember]
        [Display(Name = "Altitud de las nubes")]
        public decimal ALTITUD_AMB { get; set; }

        [DataMember]
        [Display(Name = "1/8")]
        public string UN_OCTAVO_AMB { get; set; }

        [DataMember]
        [Display(Name = "Tipo")]
        public int ID_TIPO_PRECIPITACION { get; set; }

        [DataMember]
        [Display(Name = "Intensidad")]
        public int ID_TIPO_INTENSIDAD { get; set; }

        [DataMember]
        [Display(Name = "Estado")]
        public int ID_ESTADO_PISTA { get; set; }

        [DataMember]
        [Display(Name = "Categoría")]
        public int ID_TIPO_CATEGORIA { get; set; }

        [DataMember]
        [Display(Name = "Visibilidad")]
        public int VISIBILIDAD { get; set; }

        [DataMember]
        [Display(Name = "Temperatura Exterior")]
        public decimal TEMPERATURA { get; set; }

        [DataMember]
        [Display(Name = "Helada")]
        public int ID_TIPO_HELADA { get; set; }

        [DataMember]
        [Display(Name = "Turbulencia")]
        public int ID_TIPO_TURBULENCIA { get; set; }

        [DataMember]
        [Display(Name = "Condición Visibilidad")]
        public int ID_TIPO_VISIBILIDAD { get; set; }

        [DataMember]
        [Display(Name = "Niebla")]
        public int ID_TIPO_NIEBLA { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_PRECIPITACION> T_MAE_TIPO_PRECIPITACION { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_INTENSIDAD> T_MAE_TIPO_INTENSIDAD { get; set; }

        [DataMember]
        public List<T_MAE_ESTADO_PISTA> T_MAE_ESTADO_PISTA { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_CATEGORIA> T_MAE_TIPO_CATEGORIA { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_HELADA> T_MAE_TIPO_HELADA { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_TURBULENCIA> T_MAE_TIPO_TURBULENCIA { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_VISIBILIDAD> T_MAE_TIPO_VISIBILIDAD { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_NIEBLA> T_MAE_TIPO_NIEBLA { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_NUBE> l_T_MAE_TIPO_NUBE { get; set; }
        
    }
}
