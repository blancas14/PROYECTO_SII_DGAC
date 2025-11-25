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
    public class BEReporteCapacitacionPersonal
    {
        [DataMember]
        [Display(Name = "Apellidos y/o Nombres")]
        public string NOMBRES { get; set; }

        [DataMember]
        [Display(Name = "Coordinación Técnica")]
        public List<T_GENM_COORDINACION_TECNICA> T_Genm_CT { get; set; }

        [DataMember]
        [Display(Name = "Año")]
        public List<T_MAE_ANO> T_Mae_Ano { get; set; }

        [DataMember]
        [Display(Name = "Mes")]
        public List<T_MAE_MES> T_Mae_Mes { get; set; }

        [DataMember]
        [Display(Name = "Curso")]
        public List<T_MAE_CURSO> T_Mae_Curso { get; set; }

        [DataMember]
        public List<T_GENM_CAPACITACION_PERSONAL> l_T_Genm_Capacitacion_Personal { get; set; }

        [DataMember]
        public string XID_ANO { get; set; }

        [DataMember]
        public string XID_MES { get; set; }

        [DataMember]
        public string XID_COORDINACION_TECNICA { get; set; }
        
        [DataMember]
        public string DESC_INSTRUCCION { get; set; }

        [DataMember]
        public string DESC_CURSO { get; set; }

        [DataMember]
        public string DESC_INSTITUCION { get; set; }

        [DataMember]
        public string DESC_PAIS { get; set; }

        [DataMember]
        public string DESC_CIUDAD { get; set; }

        [DataMember]
        public string HORA { get; set; }

        [DataMember]
        public string XID_CURSO { get; set; }

        [DataMember]
        [Display(Name="Esfera Instrucción")]
        public List<T_MAE_ESFERA_INSTRUCCION> l_T_Mae_EsferaInstruccion { get; set; }

        [DataMember]
        [Display(Name = "Institución")]
        public List<T_MAE_INSTITUCION> l_T_Mae_Institucion { get; set; }

        [DataMember]
        [Display(Name = "País")]
        public List<T_GENM_PAIS> l_T_GenmPais { get; set; }

    }

}
