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
    public class BEReporteVigilancia
    {
        [DataMember]
        [Display(Name = "Coordinación Técnica")]
        public List<T_GENM_COORDINACION_TECNICA> l_T_Genm_Coordinacion_Tecnica { get; set; }

        [DataMember]
        [Display(Name = "Plan de Vigilancia")]
        public List<T_GENM_PLAN_VIGILANCIA_DS> l_T_Genm_Plan_Vigilancia { get; set; }

        [DataMember]
        [Display(Name = "Razón Social")]
        public List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica { get; set; }

        [DataMember]
        [Display(Name = "Estados")]
        public List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_T_Mae_Estado_Plan_Vigi_Anual { get; set; }

        [DataMember]
        [Display(Name = "Inspector")]
        public List<T_GENM_INSPECTOR> l_T_Genm_Inspector { get; set; }

        [DataMember]
        [Display(Name = "Giro")]
        public List<T_GENM_GIRO> l_T_Genm_Giro { get; set; }

        [DataMember]
        [Display(Name = "Ciudad")]
        public List<T_GENM_CIUDAD> l_T_GENM_CIUDAD { get; set; }


        [DataMember]
        [Display(Name = "Habilitación")]
        public List<T_GENM_HABILITACION> l_T_Genm_Habilitacion { get; set; }

        [DataMember]
        [Display(Name = "Tipo Actividad")]
        public List<T_MAE_TIPO_ACTIVIDAD_DS> l_T_Mae_Tipo_Actividad_ds { get; set; }


        [DataMember]
        public List<int> l_T_Genm_Persona_Juridica_Id { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica_Id_String { get; set; }

        [DataMember]
        public List<T_GENM_INSPECTOR> l_T_Genm_Persona_Inspector_Id_String { get; set; }

        [DataMember]
        public int l_T_Genm_Plan_Vigilancia_Id { get; set; }

        [DataMember]
        public int l_T_Mae_Estado_Plan_Vigi_Anual_Id { get; set; }

        [DataMember]
        public int l_T_Genm_Coordinacion_Tecnica_Id { get; set; }

        [DataMember]
        public List<int> l_T_Genm_Inspector_Id { get; set; }

        [DataMember]
        public List<string> l_T_Genm_Giro_Id { get; set; }

        [DataMember]
        public int valorInicialEntero { get; set; }

        [DataMember]
        [Display(Name= "Ciudad")]
        public List<T_GENM_CIUDAD> l_T_Genm_Ciudad { get; set; }

        [DataMember]
        public List<string> l_T_Genm_Ciudad_Id { get; set; }

        [DataMember]
        public List<T_GENM_USUARIO> l_T_Genm_Inspector_Usuario { get; set; }

        [DataMember]
        [Display(Name = "Mes")]
        public List<int> l_T_Genm_Mes { get; set; }

        [DataMember]
        public int l_T_Genm_GiroId { get; set; }

        [DataMember]
        public int l_T_Genm_HabilitacionId { get; set; }

        [DataMember]
        public int l_T_Genm_Mes_Id { get; set; }

        [DataMember]
        public string XID_INSPECTOR { get; set; }

        //[DataMember]
        //public string XID_INSPECTOR { get; set; }
                
        //[DataMember]
        //[Display(Name = "Tipo Actividad")]
        //public List<T_MAE_TIPO_ACTIVIDAD_DS> l_T_Mae_Tipo_Actividad_ds { get; set; } 

        [DataMember]
        [Display(Name = "Tipo Inspección")]
        public List<T_MAE_TIPO_INSPECCION> l_T_Genm_Tipo_Inspeccion { get; set; }

        [DataMember]
        public int ID_TIPO_INSPECCION { get; set; }

        [DataMember]
        [Display(Name = "Mes")]
        public List<T_MAE_MES> l_T_Mae_Mes { get; set; }

        [DataMember]
        public string l_T_Genm_Coordinacion_Tecnica_Idx { get; set; }

        [DataMember]
        public string l_T_Genm_Coordinacion_Tecnica_Id_x { get; set; }

        [DataMember]
        public string l_T_Genm_Plan_Vigilancia_Idx { get; set; }

        [DataMember]
        public string l_T_Genm_Mes_Idx { get; set; }

        [DataMember]
        public string l_T_Mae_Tipo_Actividad_Idx { get; set; }

        [DataMember]
        public List<int> l_T_Genm_Ciudad_Idx { get; set; }

        [DataMember]
        public string l_T_Genm_Persona_Juridica_Idx { get; set; }

        [DataMember]
        public string  l_T_Genm_Giro_Idx { get; set; }

        [DataMember]
        public List<int> l_T_Genm_Habilitacion_Idx { get; set; }

        [DataMember]
        public List<int> l_T_Genm_Tipo_Inspeccion_Idx { get; set; }

        [DataMember]
        [Display(Name = "Aeródromo / Aeropuerto")]
        public List<T_MAE_AERODROMO> l_T_Mae_Aerodromo { get; set; }

        [DataMember]
        public List<int> l_T_Mae_Aerodromo_Idx { get; set; }

        [DataMember]
        [Display(Name = "Año del PV")]
        public List<T_MAE_ANO> l_T_Mae_Ano { get; set; }

        [DataMember]        
        public string l_T_Mae_Ano_Idx { get; set; }

        [DataMember]
        [Display(Name = "Desde")]
        public int l_T_Genm_Mes_Id_Inicio { get; set; }

        [DataMember]
        [Display(Name = "Hasta")]
        public int l_T_Genm_Mes_Id_Fin { get; set; }

        [DataMember]
        public List<int> l_T_Mae_Tipo_Actividad_DS_Idx { get; set; }

        [DataMember]
        [Display(Name = "Estado")]
        public List<T_MAE_ESTADO_DISCREPANCIA_DS> l_T_Mae_Estado_Discrepancia { get; set; }

        [DataMember]
        [Display(Name = "Estado")]
        public List<T_MAE_ESTADO_DISCREPANCIA_DS> l_T_Mae_Estado_Discrepancia_2 { get; set; }

        [DataMember]        
        public List<int> l_T_Mae_Estado_Discrepancia_Idx { get; set; }

        [DataMember]
        [Display(Name = "Tipo Inspector")]
        public List<T_MAE_TIPO_INSPECTOR> l_T_Mae_Tipo_Inspector { get; set; }

        [DataMember]
        public int l_T_Mae_Tipo_Inspector_Idx { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public int ID_ANO { get; set; }

        [DataMember]
        public int ID_MES { get; set; }
    }
}
