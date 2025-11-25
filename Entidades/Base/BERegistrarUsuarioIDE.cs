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
    public class BERegistrarUsuarioIDE
    {
        [DataMember]
        public T_GENM_PERSONA_NATURAL o_T_GENM_PERSONA_NATURAL  { get; set; }

        [DataMember]
        public T_GENM_USUARIO o_T_GENM_USUARIO { get; set; }

        [DataMember]
        public List<T_GENM_INSPECTOR> l_T_GENM_INSPECTOR { get; set; }

        [DataMember]
        public List<T_GENM_CARGO> l_T_GENM_CARGO { get; set; }

        [DataMember]
        public List<T_MAE_CARGO_IDE> l_T_MAE_CARGO_IDE { get; set; }

        [DataMember]
        public string XID_BANDEJA_IDE { get; set; }

        [DataMember]
        public string XID_INS_EMPRESA_IDE { get; set; }

        [DataMember]
        [Display(Name = "Inspector Encargado")]
        public int ID_INSPECTOR { get; set; }

        [DataMember]
        [Display(Name = "Cargo")]
        public int ID_CARGO { get; set; }

        [DataMember]
        [Display(Name = "Tipos de IDE")]
        public int ID_CARGO_IDE { get; set; }

        [DataMember]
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
        public int FLG_CLAVE { get; set; }

        [DataMember]
        [Display(Name = "Giro")]
        public int ID_GIRO { get; set; }

        [DataMember]
        [Display(Name = "Habilitación")]
        public int ID_HABILITACION { get; set; }

        [DataMember]
        [Display(Name = "Lista Verificacion")]
        public int ID_LISTA_VERIFICACION_DSA { get; set; }

        [DataMember]
        [Display(Name = "Tipo Inspección")]
        public int ID_TIPO_INSPECCION { get; set; }

        [DataMember]
        public List<T_GENM_LISTA_VERIFICACION_DSA> l_T_GENM_LISTA_VERIFICACION { get; set; }

        [DataMember] 
        public HttpPostedFileBase[] file_solicitud { get; set; }

        [DataMember]
        [Display(Name = "Fecha Vencimiento")]
        public DateTime? FECHA_CADUCIDAD { get; set; }

        [DataMember]
        [Display(Name = "Nro Correlativo")]
        public int NRO_CORRELATIVO { get; set; }

        [DataMember]
        public List<T_MAE_ACCESO_LISTA_IDE> l_T_MAE_ACCESO_LISTA_IDE { get; set; }

    }
}
