using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public partial class T_GENM_NOTAM
    {
        public T_GENM_NOTAM(){}

        [DataMember]
        public string XID_NOTAM { get; set; }

        [DataMember]
        public string XID_AERODROMO { get; set; }

        [DataMember]
        public string IATA { get; set; }

        [DataMember]
        public string NUMERO_GENERADO { get; set; }

        [DataMember]
        public string FECHA_HORA_INICIO { get; set; }

        [DataMember]
        public string FECHA_HORA_FIN { get; set; }

        [DataMember]
        public string LOGIN { get; set; }

        [DataMember]
        public string FECHA_REGISTRO { get; set; }

        [DataMember]
        public string ARCHIVO_LISTA { get; set; }

        [DataMember]
        public List<T_MAE_ANO> l_T_Mae_Ano { get; set; }

        [DataMember]
        public List<T_MAE_AERODROMO> l_T_Mae_Aerodromo { get; set; }

        [DataMember]
        public List<T_GEND_ARCHIVO_NOTAM> l_T_Gend_Archivo_Notam { get; set; }

        [DataMember]
        public HttpPostedFileBase[] file_archivo { get; set; }

        [DataMember]
        public int ID_MONITOREO_NOTAM { get; set; }

        [DataMember]
        public List<T_GENM_MONITOREO_NOTAM> l_T_Genm_Monitoreo { get; set; }

        [DataMember]
        public List<T_GENM_NOTAM> l_T_Genm_Notam { get; set; }

    }
}
