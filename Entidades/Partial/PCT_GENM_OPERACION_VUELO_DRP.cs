using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_OPERACION_VUELO_DRP 
    {
        public T_GENM_OPERACION_VUELO_DRP() { }

        [DataMember]
        public string XID_OPERACION_VUELO { get; set; }
        [DataMember]
        public string XID_FILE_OPERACION { get; set; }
        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        public string RAZON_SOCIAL { get; set; }
        [DataMember]
        public bool FLAG_USUARIO_INTERNO { get; set; }
        [DataMember]
        public List<T_MAE_ANO> l_MAE_ANO { get; set; }
        [DataMember]
        public List<T_MAE_MES> l_MAE_MES { get; set; }
        [DataMember]
        public List<T_MAE_FORMATO_OPERACION> l_MAE_FORMATO_OPERACION { get; set; }
        [DataMember]
        public int ID_FORMATO_OPERACION { get; set; }

        [DataMember]
        public string TIPO_SERVICIO { get; set; }
        [DataMember]
        public string FAB_MOD_AERONAVE { get; set; }
        [DataMember]
        public string DESC_ORIGEN { get; set; }
        [DataMember]
        public string DEPART_UBI_ORIGEN { get; set; }
        [DataMember]
        public string DESC_DESTINO { get; set; }
        [DataMember]
        public string DEPART_UBI_DESTINO { get; set; }
        [DataMember]
        public decimal CARGA_INTERNA { get; set; }
        [DataMember]
        public decimal CARGA_EXTERNA { get; set; }
        [DataMember]
        public int MOVIMIENTO { get; set; }
        [DataMember]
        public decimal CAP_BODEGA { get; set; }
        [DataMember]
        public List<T_GENM_FILE_OPERA_VUELO_DRP> l_GENM_FILE_OPERA_VUELO_DRP  { get; set; }
        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string DESC_FORMATO { get; set; }
        [DataMember]
        public string DESC_FECHA_OPERACION { get; set; }
        [DataMember]
        public string LOGIN { get; set; }
        [DataMember]
        public string STR_FEC_REG { get; set; }
        [DataMember]
        public int TOT_REG { get; set; }
    }
}
