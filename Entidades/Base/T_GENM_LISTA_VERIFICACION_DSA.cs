using Entidades.Helpers;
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
    public partial class T_GENM_LISTA_VERIFICACION_DSA : BEPaginacion
    {
        [DataMember]
        public int ID_LISTA_VERIFICACION_DSA { get; set; }

        [DataMember]
        [Required]
        [Display(Name = "Tipo Inspección")]
        public List<int> ID_TIPO_INSPECCIONES { get; set; }

        [DataMember]
        [Required]
        [Display(Name = "Tipo Actividad")]
        public List<int> ID_TIPO_ACTIVIDADES { get; set; }

        [DataMember]
        [Required]
        [Display(Name = "Coordinación Técnica")]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        [Required]
        [Display(Name = "Giro")]
        public List<int> ID_GIROS { get; set; }

        [DataMember]
        [Required]
        [Display(Name = "Habilitación")]
        public List<int> ID_HABILITACIONES { get; set; }
                
        [DataMember]
        [Required]
        [Display(Name = "Lista Asociada")]
        public List<int> ID_LISTA_ASOCIADA { get; set; }

        [DataMember]
        [Required]
        [Display(Name = "Datos Inspeccion")]
        public List<int> ID_DATO_LISTAS_DSA { get; set; }
               
        [DataMember]
        [Required]
        [Display(Name = "Código")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [Required]
        [Display(Name = "Descripción")]
        public string NOMBRE_LISTA { get; set; }

        [DataMember]
        [Required]
        [Display(Name = "Código")]
        public string DESCRIPCION_LISTA { get; set; }
        
        [DataMember]
        [Display(Name = "Activo?")]
        [DataColumn("ACTIVO", Order = 7)]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        [Display(Name = "Activo?")]
        public bool FLG_ASOCIADO { get; set; }

        [DataMember]        
        public bool FLG_CREADO { get; set; }

        [DataMember]
        public bool FLG_BASE { get; set; }

        [DataMember]
        [Display(Name = "Tramo")]
        public bool FLG_LUGAR { get; set; }
        
        [DataMember]
        public List<T_MAE_TIPO_INSPECCION> l_T_MAE_TIPO_INSPECCION { get; set; }
        
        [DataMember]
        public List<T_GENM_COORDINACION_TECNICA> l_T_GENM_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public List<T_GENM_GIRO> l_T_GENM_GIRO { get; set; }

        [DataMember]
        public List<T_GENM_HABILITACION> l_T_GENM_HABILITACION { get; set; }

        [DataMember]
        public List<T_GENM_HABILITACION> l_T_GENM_HABILITA_LISTA { get; set; }

        [DataMember]
        public List<T_GEND_LISTA_ASOCIADA_DSA> l_T_GEND_LISTA_ASOCIADA_DSA { get; set; }

        [DataMember]
        public List<T_GENM_DATOS_LISTA_DSA> l_T_GENM_DATOS_LISTA_DSA { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_ACTIVIDAD_DS> l_T_MAE_TIPO_ACTIVIDAD { get; set; }
        
        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        [Display(Name = "Revisión")]
        public int? REVISION { get; set; }

        [DataMember]
        [Display(Name = "Fecha Revisión")]
        public DateTime? FECHA_REVISION { get; set; }

        [DataMember]
        public int COD_LISTA_PS { get; set; }

        [DataMember]
        public bool FLG_ACTIVO { get; set; }

        [DataMember]
        public bool FLG_REVISION { get; set; }

        [DataMember]
        public int ID_TIPO_CONFIGURACION { get; set; }

    }
}
