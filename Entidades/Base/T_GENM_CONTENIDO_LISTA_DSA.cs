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
    public partial class T_GENM_CONTENIDO_LISTA_DSA : BEPaginacion
    {
        [DataMember]
        public int ID_CONTENIDO_LISTA_DSA { get; set; }

        [DataMember]
        public int ID_LISTA_VERIFICACION_DSA { get; set; }

        [DataMember]
        [Display(Name = "Referencia")]
        public string REFERENCIA { get; set; }

        [DataMember]
        [Display(Name = "Referencia")]
        public string REFERENCIA2 { get; set; }

        [DataMember]
        [Display(Name = "Descripcion")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [Display(Name = "Índice SMS")]
        public string INDICE { get; set; }

        [DataMember]
        public int ORDEN { get; set; }

        [DataMember]
        public int POSICION { get; set; }

        [DataMember]
        public int ID_CONTENIDO_ORIGEN { get; set; }

        [DataMember]
        [Display(Name = "La Referencia es un Título?")]
        public bool FLG_TITULO { get; set; }

        [DataMember]
        [Display(Name = "Es un Texto Ayuda?")]
        public bool FLG_AYUDA { get; set; }
        
        [DataMember]
        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        [Display(Name = "Sustento")]
        public int ID_RAP_LISTA_DSA { get; set; }

        [DataMember]
        public List<T_GENM_RAP_LISTA_DSA> T_GENM_RAP_LISTA_DSA { get; set; }

        [DataMember]
        public string XID_TIPO_SUSTENTO_RAP { get; set; }

        [DataMember]
        public int ID_ESTADO_RBS { get; set; }

        [DataMember]
        public int ID_ORI_PEL_IDR { get; set; }        

        [DataMember]
        public string OBS_LOGRO { get; set; }

        [DataMember]
        public string P_PRESENTE { get; set; }

        [DataMember]
        public string P_ADECUADO { get; set; }

        [DataMember]
        public string P_OPERATIVO { get; set; }

        [DataMember]
        public string P_EFICAZ { get; set; }

        [DataMember]
        public string P_NINGUNO { get; set; }

        [DataMember]
        [Display(Name = "PESO SMS")]
        public string PESO { get; set; }

        [DataMember]
        public string PUNTOS { get; set; }

        [DataMember]
        [Display(Name = "Es un Grupo Orientación?")]
        public bool FLG_ORIENTACION { get; set; }
    }
}
