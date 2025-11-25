using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public partial class T_GENM_DISCUSION_SLOT
    {
        public T_GENM_DISCUSION_SLOT() { }

        [DataMember]
        public string XID_DISCUSION_SLOT { get; set; }

        [DataMember]
        public T_GEND_DET_DISCUS_SLOT o_T_GEND_DET_DISCUS_SLOT { get; set; }

        [DataMember]
        public List<T_MAE_AERODROMO> l_T_Mae_Aerodromo { get; set; }

        [DataMember]
        public List<T_MAE_TEMPORADA_SLOT> l_T_Mae_Temporada_Slot { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> l_T_Mae_Empresa { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_OPERA_SLOT> l_T_Mae_Tipo_Operacion_Slot { get; set; }

        [DataMember]
        public List<T_MAE_SITUACION_SLOT> l_T_Mae_Situacion_Slot { get; set; }

        [DataMember]
        public List<T_GEND_DET_DISCUS_SLOT> l_T_GEND_DET_DISCUS_SLOT { get; set; }        

        [DataMember]
        public HttpPostedFileBase[] file_archivo { get; set; }

        [DataMember]
        public string COMENTARIO { get; set; }

        [DataMember]
        public string DESC_AEROPUERTO_OD { get; set; }

        [DataMember]
        public string DESC_TEMPORADA { get; set; }

        [DataMember]
        public string DESC_SITUACION { get; set; }

        [DataMember]
        public string DESC_TIPO_OPERACION { get; set; }

        [DataMember]
        public string DESC_FECHA_INICIO_PROG { get; set; }

        [DataMember]
        public string DESC_FECHA_FIN_PROG { get; set; }


        [DataMember]
        public string DESC_FECHA_FIN_PLAZO { get; set; }
                        
        [DataMember]
        public string DESC_EMPRESA { get; set; }

        [DataMember]
        public bool FLG_TURNO { get; set; }

        [DataMember]
        public bool FLG_FINALIZADO { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public List<T_MAE_ANO> l_T_Mae_Ano { get; set; }

        [DataMember]
        public List<T_GENM_DISCUSION_SLOT> l_T_Genm_Discusion_Slot { get; set; }

        [DataMember]
        public string NUMERO_GENERADO { get; set; }

        [DataMember]
        public List<T_GEND_CORREO_PROCESO_DGAC> l_T_GEND_CORREO_PROCESO_MAIN { get; set; }

        [DataMember]
        public List<T_GEND_CORREO_PROCESO_DGAC> l_T_GEND_CORREO_PROCESO_DGAC { get; set; }

        [DataMember]
        public int ID_CODIGO { get; set; }

        [DataMember]
        public int ID_PERFIL { get; set; }

        [DataMember]
        public List<T_GENM_DISCUSION_SLOT> l_T_Genm_Numero_Vuelo { get; set; }


    }
}
