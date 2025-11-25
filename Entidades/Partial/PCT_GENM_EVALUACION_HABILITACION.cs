using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_EVALUACION_HABILITACION
    {
        public T_GENM_EVALUACION_HABILITACION()
        { }

        [DataMember]
        public string XID_EVALUACION_HABILITACION { get; set; }

        [DataMember]
        public string XID_HABILITACION_LIC { get; set; }

        [DataMember]
        public string XID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        public string XID_TIPO_EVALUACION_LIC { get; set; }

        [DataMember]
        public string XID_TIPO_HABILITACION_LIC { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        public string DES_TIPO_EVALUACION { get; set; }

        [DataMember]
        public string DES_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string TIPO_HABILITACION { get; set; }

        [DataMember]
        public string NUMERO_CERTIFICADO { get; set; }

        [DataMember]
        public string TIPO_EVALUACION { get; set; }

        [DataMember]
        public string XFECHA_EXPEDICION { get; set; }

        [DataMember]
        public string XFECHA_VENCIMIENTO { get; set; }


        [DataMember]
        public string XFECHA_PRORROGA { get; set; }

        [DataMember]
        public string XFECHA_PROX_EVALUACION { get; set; }

        [DataMember]
        public string XFECHA_ACTUALIZACION { get; set; }

        [DataMember]
        public string XFLG_PRORROGA { get; set; }

        [DataMember]
        public bool FLG_SUSPENCION { get; set; } 
    }
}
