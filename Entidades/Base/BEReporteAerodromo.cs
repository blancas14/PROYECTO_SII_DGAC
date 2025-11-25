using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public class BEReporteAerodromo
    {
        [DataMember]
        public int ID_MES { get; set; }

        [DataMember]
        public int ID_ANO { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string DESC_MES { get; set; }

        [DataMember]
        public string DESC_ANIO { get; set; }

        [DataMember]
        public string PORCENTAJE_OPERACION { get; set; }

        [DataMember]
        public string DESC_OPERACION { get; set; }

        [DataMember]
        public string XFEC_OPERACION { get; set; }

        [DataMember]
        public string OACI_ORIGEN { get; set; }

        [DataMember]
        public string OACI_DESTINO { get; set; }

        [DataMember]
        public int PASJ_PAG_DIR { get; set; }

        [DataMember]
        public int PASJ_CONEX { get; set; }

        [DataMember]
        public int PASJ_NO_PAG { get; set; }

        [DataMember]
        public int PASJ_TRANSITO { get; set; }

        [DataMember]
        public int TOT_PASJ { get; set; }

        [DataMember]
        public int TOT_INFAN { get; set; }

        [DataMember]
        public decimal CARGA_DIR { get; set; }

        [DataMember]
        public decimal CARGA_CONEX { get; set; }

        [DataMember]
        public decimal TOT_CARGA { get; set; }

        [DataMember]
        public decimal CORREO_DIR { get; set; }

        [DataMember]
        public decimal CORREO_CONEX { get; set; }

        [DataMember]
        public decimal TOT_CORREO { get; set; }

        [DataMember]
        public int VUEL_REALI { get; set; }

        [DataMember]
        public decimal DISTANCIA { get; set; }

        [DataMember]
        public int CAP_ASIEN { get; set; }

        [DataMember]
        public decimal FAC_OCU_PASJ { get; set; }

        [DataMember]
        public decimal CAP_CARGA { get; set; }

        [DataMember]
        public decimal FAC_OCU_CARGA { get; set; }

        [DataMember]
        public string NUM_VUELO { get; set; }

        [DataMember]
        public string MATRICULA { get; set; }

        [DataMember]
        public string FAB_AERONAVE { get; set; }

        [DataMember]
        public string MOD_AERONAVE { get; set; }

        [DataMember]
        public string ESTADO { get; set; }

        [DataMember]
        public string OBSERVACION { get; set; }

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
        public List<T_MAE_MES> l_T_Mae_Mes { get; set; }

        [DataMember]
        public List<T_MAE_ANO> l_T_Mae_Ano { get; set; }

        [DataMember]
        public List<T_MAE_PV_TIPO_AMBITO> l_T_Mae_Tipo_Ambito { get; set; }

        [DataMember]
        public List<BEReporteAerodromo> l_T_Operacion_Vuelo { get; set; }

        [DataMember]
        public string RESULT_PASAJERO { get; set; }

        [DataMember]
        public string RESULT_VUELO { get; set; }

        [DataMember]
        public List<int> l_Ano_Id { get; set; }

        [DataMember]
        public string ANIO_2018 { get; set; }

        [DataMember]
        public string ANIO_2019 { get; set; }

        [DataMember]
        public int ID_TIPO_AMBITO { get; set; }

        [DataMember]
        public int ID_FORMATO_OPERACION { get; set; }

        [DataMember]
        public int ID_AERODROMO { get; set; }

        [DataMember]
        public string CONTINENTE { get; set; }

        [DataMember]
        public string PAIS { get; set; }

        [DataMember]
        public string CIUDAD { get; set; }

        [DataMember]
        public string ORIGEN { get; set; }

        [DataMember]
        public string DESTINO { get; set; }

        [DataMember]
        public string PORCENTAJE_PASAJERO { get; set; }

        [DataMember]
        public string PORCENTAJE_VUELO { get; set; }

        [DataMember]
        public List<int> l_ID_FORMATO_OPERACION { get; set; }

        [DataMember]
        public List<string> l_ID_CIUDAD { get; set; }

        [DataMember]
        public List<string> l_ID_CONTINENTE { get; set; }

        [DataMember]
        public List<string> l_ID_PAIS { get; set; }

        [DataMember]
        public List<string> l_ID_DEPARTAMENTO { get; set; }

        [DataMember]
        public string DEPARTAMENTO { get; set; }

        [DataMember]
        public List<int> l_ID_TIPO_AMBITO { get; set; }

        [DataMember]
        public List<BEReporteAerodromo> l_T_Rpt_Ano { get; set; }

        [DataMember]
        public List<BEReporteAerodromo> l_T_Rpt_Ano_Mes { get; set; }

    }
}
