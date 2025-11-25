using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_CAPACITACION_PERSONAL
    {
        public T_GENM_CAPACITACION_PERSONAL() { }

        [DataMember]
        public string XID_CAPACITACION_PERSONAL { get; set; }

        [DataMember]
        public string XID_TRABAJADOR { get; set; }

        [DataMember]
        public string XID_ESFERA_INSTRUCCION { get; set; }

        [DataMember]
        public string XID_CURSO { get; set; }

        [DataMember]
        public string XID_MES { get; set; }

        [DataMember]
        public string XID_ANO { get; set; }

        [DataMember]
        public string XID_PAIS { get; set; }

        [DataMember]
        public string XID_CIUDAD { get; set; }

        [DataMember]
        public string XID_INSTITUCION { get; set; }

        [DataMember]
        public string NOMBRE_PERSONAL { get; set; }

        [DataMember]
        public string HORAS_MINUTOS { get; set; }

        [DataMember]
        [Display(Name = "Instrucción")]
        public List<T_MAE_ESFERA_INSTRUCCION> T_MAE_ESFERA_INSTRUCCION { get; set; }

        [DataMember]
        [Display(Name = "Curso")]
        public List<T_MAE_CURSO> T_MAE_CURSO { get; set; }

        [DataMember]
        [Display(Name = "Institución")]
        public List<T_MAE_INSTITUCION> T_MAE_INSTITUCION { get; set; }

        [DataMember]
        [Display(Name = "Año")]
        public List<T_MAE_ANO> T_MAE_ANO { get; set; }

        [DataMember]
        [Display(Name = "Mes")]
        public List<T_MAE_MES> T_MAE_MES { get; set; }

        [DataMember]
        [Display(Name = "País")]
        public List<T_GENM_PAIS> T_GENM_PAIS { get; set; }
        
        [DataMember]
        [Display(Name = "Ciudad")]
        public List<T_GENM_CIUDAD> T_GENM_CIUDAD { get; set; }

        [DataMember]
        public string DESC_ANIO { get; set; }

        [DataMember]
        public string DESC_MES { get; set; }

        [DataMember]
        public string DESC_ESFERA { get; set; }

        [DataMember]
        public string DESC_CURSO { get; set; }

        [DataMember]
        public string DESC_INSTITUCION { get; set; }

        [DataMember]
        public string DESC_PAIS { get; set; }

        [DataMember]
        public string DESC_CT { get; set; }

        [DataMember]
        public string DESC_CIUDAD { get; set; }

        [DataMember]
        public string N_HORAS { get; set; }

        [DataMember]
        public string N_MINUTOS { get; set; }

        [DataMember]
        public string XID_CATEGORIA_CAPACITACION { get; set; }

        [DataMember]
        public string XID_DPROGRAMA_CAPACITACION { get; set; }

        [DataMember]
        [Display(Name="Categoria:")]
        public string DESC_CATEGORIA { get; set; }

        [DataMember]
        public T_GENM_HCAPACITACION_PERSONAL o_GENM_HCAPACITACION_PERSONAL { get; set; }

        [DataMember]
        public bool FLG_ESPECIALIDAD { get; set; }

        [DataMember]
        [Display(Name = "Especialidad:")]
        public string DESC_ESPECIALIDAD { get; set; }

        [DataMember]
        public bool FLG_CATEGORIZADO { get; set; }

        [DataMember]
        public bool FLG_FILE { get; set; }

        [DataMember]
        public string XID_CAPACITACION_FILE { get; set; }

        [DataMember]
        public string DESC_CAT_ESP { get; set; }
        [DataMember]
        public List<T_GEND_PROGRAMA_ESPECIALIDAD> L_T_GEND_PROGRAMA_ESPECIALIDAD { get; set; }

    }
}
