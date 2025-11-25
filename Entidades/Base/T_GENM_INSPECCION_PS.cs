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
    public partial class T_GENM_INSPECCION_PS
    {
        [DataMember]
        public int ID_INSPECCION_PS { get; set; }

        [DataMember]
        public int ID_LISTA_PRUEBA_SEGURIDAD { get; set; }

        [DataMember]
        public int ID_PLAN_ANUAL_PS { get; set; }

        [DataMember]
        public int ID_PLAN_PRUEBA_SEGURIDAD { get; set; }

        [DataMember]
        public int ID_CIUDAD { get; set; }

        [DataMember]
        [Display(Name = "Año")]
        public int ID_ANO { get; set; }

        [DataMember]
        [Display(Name = "Mes")]
        public int ID_MES { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public int ID_GIRO { get; set; }

        [DataMember]
        public int ID_HABILITACION { get; set; }

        [DataMember]
        public int ID_TIPO_PRUEBA_SEGURIDAD { get; set; }

        [DataMember]
        public int ID_INSPECTOR { get; set; }

        [DataMember]
        [Display(Name = "Ejecutor")]
        public int ID_EJECUTOR { get; set; }

        [DataMember]
        [Display(Name = "Observación")]
        public string OBSERVACION { get; set; }

        [DataMember]
        [Display(Name = "Fecha Prueba")]
        public DateTime? FECHA_PRUEBA { get; set; }

        [DataMember]
        [Display(Name = "Hora")]
        public string HORA_INICIO { get; set; }

        [DataMember]
        [Display(Name = "Hora Fin")]
        public string HORA_FIN { get; set; }

        [DataMember]
        [Display(Name = "Activo?")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public string FLG_SATISFACTORIO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public T_GENM_PLAN_ANUAL_PS o_T_GENM_PLAN_ANUAL_PS { get; set; }

        [DataMember]
        public List<T_GENM_PLAN_PRUEBA_SEGURIDAD> l_T_GENM_PLAN_PRUEBA_SEGURIDAD { get; set; }

        [DataMember]
        public List<T_GENM_INSPECTOR> l_T_GENM_INSPECTOR { get; set; }

        [DataMember]
        public List<T_GENM_CONTENIDO_LISTA_PS> l_T_GENM_CONTENIDO_LISTA_PS { get; set; }

        [DataMember]
        public List<T_GENM_LISTA_PRUEBA_SEGURIDAD> l_T_GENM_LISTA_PRUEBA_SEGURIDAD { get; set; }

        [DataMember]
        public T_GENM_EJECUTOR_PS o_T_GENM_EJECUTOR_PS { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_DOCUMENTO> T_MAE_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string NUMERO_GEN { get; set; }

        [DataMember]
        public string ANIO_GEN { get; set; }

        [DataMember]
        [Display(Name = "La Inspección tiene discrepancias?")]
        public bool FLG_SUCEESS { get; set; }

        [DataMember]
        [Display(Name = "Prueba Realizada")]
        public string DESC_TIPO_PRUEBA_ADI { get; set; }
                

    }
}
