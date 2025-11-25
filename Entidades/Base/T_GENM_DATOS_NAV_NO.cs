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
    public partial class T_GENM_DATOS_NAV_NO
    {
        [DataMember]
        public int ID_DATOS_NAV_NO { get; set; }

        [DataMember]
        public int ID_SUCESO_NO { get; set; }

        [DataMember]
        [Display(Name = "Categoría")]
        public int ID_CATEGORIA_SUCESO_NAV { get; set; }

        [DataMember]
        [Display(Name = "Frecuencia RTF")]
        public string FRECUENCIA_RTF { get; set; }

        [DataMember]
        [Display(Name = "Equipo Vigilancia")]
        public int ID_EQUIPO_VIGILANCIA { get; set; }
                
        [DataMember]
        public bool FLG_FUNCIONAMIENTO_EQUIPO_NAV { get; set; }

        [DataMember]
        public string OBS_FUNCIONAMIENTO_EQUIPO_NAV { get; set; }

        [DataMember]
        public bool FLG_CONTACTO_VISUAL_NAV { get; set; }

        [DataMember]
        public bool FLG_CONDICION_AFECTA_NAV { get; set; }

        [DataMember]
        public int ID_CONDICION_METEROLOGICA { get; set; }

        [DataMember]
        [Display(Name = "Clase Aéreo")]
        public int ID_CLASE_SUCESO { get; set; }

        [DataMember]
        [Display(Name = "Espacio Aéreo")]
        public int ID_ESPACIO_SUCESO { get; set; }

        [DataMember]
        [Display(Name = "Servicio ATS")]
        public int ID_SERVICIO_ATS { get; set; }

        [DataMember]
        [Display(Name = "Servicio ATC")]
        public int ID_SERVICIO_ATC { get; set; }

        [DataMember]
        [Display(Name = "Fase Vuelo")]
        public int ID_FASE_VUELO_NAV { get; set; }

        [DataMember]
        public bool FLG_PERDIDA_SEPARACION_NAV { get; set; }

        [DataMember]
        [Display(Name = "Separación Horizontal")]
        public string SEPARACION_HORIZONTAL { get; set; }

        [DataMember]
        [Display(Name = "Separación Vertical")]
        public string SEPARACION_VERTICAL { get; set; }

        [DataMember]
        public int ID_CONFLICTO { get; set; }

        [DataMember]
        public int ID_TIPO_CONFLICTO { get; set; }

        [DataMember]
        public bool FLG_TRAFICO_ATC { get; set; }

        [DataMember]
        public bool FLG_MANIOBRA_EVASION { get; set; }

        [DataMember]
        public bool FLG_FACILITA_ATC { get; set; }

        [DataMember]
        [Display(Name = "Dependencia ATS")]
        public int ID_DEPENDENCIA_ATS { get; set; }

        [DataMember]
        [Display(Name = "Tiempo Descanso")]
        public string TIEMPO_DESCANSO { get; set; }

        [DataMember]
        [Display(Name = "Comienzo Turno")]
        public string COMIENZO_TURNO { get; set; }

        [DataMember]
        public bool FLG_GRABACION_RADAR { get; set; }

        [DataMember]
        public bool FLG_GRABACION_RTF { get; set; }

        [DataMember]
        public List<T_MAE_CATEGORIA_SUCESO_NAV> T_MAE_CATEGORIA_SUCESO_NAV { get; set; }

        [DataMember]
        public List<T_MAE_EQUIPO_VIGILANCIA> T_MAE_EQUIPO_VIGILANCIA { get; set; }
        
        [DataMember]
        public List<T_MAE_CONDICION_METEROLOGICA> T_MAE_CONDICION_METEROLOGICA { get; set; }

        [DataMember]
        public List<T_MAE_CLASE_SUCESO> T_MAE_CLASE_SUCESO { get; set; }

        [DataMember]
        public List<T_MAE_ESPACIO_SUCESO> T_MAE_ESPACIO_SUCESO { get; set; }

        [DataMember]
        public List<T_MAE_SERVICIO_ATS> T_MAE_SERVICIO_ATS { get; set; }

        [DataMember]
        public List<T_MAE_SERVICIO_ATC> T_MAE_SERVICIO_ATC { get; set; }

        [DataMember]
        public List<T_MAE_FASE_VUELO_NAV> T_MAE_FASE_VUELO_NAV { get; set; }
        [DataMember]
        public List<T_MAE_CONFLICTO> T_MAE_CONFLICTO { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_CONFLICTO> T_MAE_TIPO_CONFLICTO { get; set; }

        [DataMember]
        public List<T_MAE_DEPENDENCIA_ATS> T_MAE_DEPENDENCIA_ATS { get; set; }

        


    }
}