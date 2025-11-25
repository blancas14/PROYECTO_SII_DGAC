using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public partial class T_GENM_ASIGNA_SLOT
    {
        public T_GENM_ASIGNA_SLOT()
        {

        }

        [DataMember]
        public string XID_ASIGNA_SLOT { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string ARCHIVO { get; set; }

        [DataMember] 
        public HttpPostedFileBase[] file_archivo { get; set; }

        [DataMember]
        public int ID_TEMPORADA_SLOT { get; set; }

        [DataMember]
        public int ID_ETIQUETA_SLOT { get; set; }

        [DataMember]
        public int ID_AERODROMO { get; set; }

        [DataMember]
        public int ID_AERODROMO_OD { get; set; }

        [DataMember]
        public int ID_TIPO_SERVICIO_SERV { get; set; }

        [DataMember]
        public int ID_TIPO_OPERA_SLOT { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string S_FECHA_UTC { get; set; }

        [DataMember]
        public string CODIGO_OACI { get; set; }

        [DataMember]
        public string S_FECHA_LT { get; set; }

        [DataMember]
        public string LOGIN { get; set; }

        [DataMember]
        public string DESC_ETIQUETA { get; set; }

        [DataMember]
        public string FECHA_REGISTRO { get; set; }


        [DataMember]
        public List<T_MAE_ETIQUETA_SLOT> l_T_Mae_Etiqueta_Slot { get; set; }

        [DataMember]
        public List<T_MAE_TEMPORADA_SLOT> l_T_Mae_Temporada_Slot { get; set; }

        [DataMember]
        public List<T_MAE_TEMPORADA_SLOT> l_T_Mae_Temporada_Slot_Inicial { get; set; }


        [DataMember]
        public List<T_MAE_AERODROMO> l_T_Mae_Aerodromo { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_OPERA_SLOT> l_T_Mae_Tipo_Operacion_Slot { get; set; }

        [DataMember]
        public List<T_GENM_DISCUSION_SLOT> l_T_Genm_Numero_Vuelo { get; set; }

        [DataMember]
        public string S_FECHA_INICIO_UTC { get; set; }

        [DataMember]
        public string S_FECHA_FIN_UTC { get; set; }

        [DataMember]
        public string S_FECHA_INICIO_LT { get; set; }

        [DataMember]
        public string S_FECHA_FIN_LT { get; set; }
    }
}
