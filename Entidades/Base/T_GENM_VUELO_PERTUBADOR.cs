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
    public partial class T_GENM_VUELO_PERTUBADOR : BEPaginacion
    {
        [DataMember]
        public int ID_VUELO_PERTUBADOR { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        [Display(Name = "Nro Vuelo")]
        public string NRO_VUELO { get; set; }

        [DataMember]
        [Display(Name = "Fecha Incidente")]
        public DateTime? FECHA_INCIDENTE { get; set; }

        [DataMember]
        [Display(Name = "Ciudad Origen")]
        public int ID_CIUDAD_ORIGEN { get; set; }

        [DataMember]
        [Display(Name = "Ciudad Destino")]
        public int ID_CIUDAD_DESTINO { get; set; }
        
        [DataMember]
        public string OBS_INCIDENTE { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public string NUMERO_GEN { get; set; }

        [DataMember]
        public string ANIO_GEN { get; set; }

        [DataMember]
        [Display(Name = "Empresa")]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public List<T_GENM_CIUDAD> l_T_GENM_CIUDAD { get; set; }

        [DataMember]
        public T_GENM_PASAJERO_PERTUBADOR o_T_GENM_PASAJERO_PERTUBADOR { get; set; }

        [DataMember]
        public List<T_MAE_TIPIFICACION> l_T_MAE_TIPIFICACION { get; set; }

        [DataMember]
        public List<T_MAE_ACCION> l_T_MAE_ACCION { get; set; }

        [DataMember]
        [Display(Name = "Nombre Tripulación")]
        public string OBS_TRIPULACION { get; set; }

        public HttpPostedFileBase[] file_declaracion { get; set; }

        public HttpPostedFileBase[] file_evento { get; set; }

        [DataMember]
        public List<T_GEND_ARCHIVO_VUELO> l_T_GEND_ARCHIVO_VUELO { get; set; }

        [DataMember]
        public int ID_ESTADO_REGISTRO { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA { get; set; }

        [DataMember]        
        public List<T_MAE_MES> l_T_MAE_MES { get; set; }

        [DataMember]        
        public List<T_MAE_ANO> l_T_MAE_ANO { get; set; }

        [DataMember]
        public int ID_ANO_ID { get; set; }

        [DataMember]        
        public int ID_MES_INICIO { get; set; }

        [DataMember]
        public int ID_MES_FIN { get; set; }
    }
}
