using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_CERTIFICADO_INSTRUCTOR : BEPaginacion
    {
        [DataMember]
        public int ID_CERTIFICADO_INSTRUCTOR { get; set; }

        [DataMember]
        public int ID_ACRONIMO { get; set; }

        [DataMember]
        public int ID_MATERIA_AVSEC { get; set; }

        [DataMember]
        public int ID_PERSONA_NATURAL { get; set; }

        [DataMember]
        public int ID_INSTRUCTOR { get; set; }

        [DataMember]
        public int ID_CARGO { get; set; }

        [DataMember]
        public DateTime FEC_EXPEDICION { get; set; }

        [DataMember]
        public DateTime FEC_VENCIMIENTO { get; set; }

        [DataMember]
        public string NOMBRE_INSTRUCTOR { get; set; }

        [DataMember]
        public string ARCHIVO_FOTO { get; set; }

        [DataMember]
        public string NUMERO_GENERADO { get; set; }

        [DataMember]
        public string ANIO_GENERADO { get; set; }

        [DataMember]
        public List<T_MAE_ACRONIMO> l_T_MAE_ACRONIMO { get; set; }

        [DataMember]
        public List<T_MAE_MATERIA_AVSEC> l_T_MATERIA_AVSEC { get; set; }

        [DataMember]
        public List<T_GENM_CARGO> l_T_GENM_CARGO { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_NATURAL> l_T_GENM_PERSONA_NATURAL { get; set; }

        [DataMember]
        public HttpPostedFileBase FILE_ARCHIVO_FOTO { get; set; }

        

        [DataMember]
        [Display(Name = "Activo?")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }

        
    }
}
