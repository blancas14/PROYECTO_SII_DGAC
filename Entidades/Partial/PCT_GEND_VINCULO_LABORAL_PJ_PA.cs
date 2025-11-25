using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_VINCULO_LABORAL_PJ_PA
    {
        public T_GEND_VINCULO_LABORAL_PJ_PA() { }

        [DataMember]
        public string XID_VINCULO_LABORAL_PJ_PA { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        public string XID_GIRO { get; set; }

        [DataMember]
        public string XID_TIPO_FUNCION { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string DESCRIPCION_FUNCION { get; set; }

        [DataMember]
        [Display(Name = "Fecha de Inicio")]
        public string XFECHA_INICIO { get; set; }

        [DataMember]
        [Display(Name = "Fecha de Término")]
        public string XFECHA_TERMINO { get; set; }

        [DataMember]
        public string XFECHA_CONTRATO { get; set; }

        [DataMember]
        [Display(Name = "Nombre de la persona")]
        public string NOMBRE { get; set; }

        [DataMember]
        public string ESTADO { get; set; }

        public List<T_MAE_TIPO_DOCUMENTO> T_Mae_Tipo_Documento { get; set; }

        public List<T_MAE_TIPO_FUNCION> T_Mae_Tipo_Funcion { get; set; }

        [Display(Name = "Tipo de Documento")]
        public string XTIPODOCUMENTO { get; set; }

        [Display(Name = "Nº de Documento")]
        public string NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        public string TITULO { get; set; }
    }
}
