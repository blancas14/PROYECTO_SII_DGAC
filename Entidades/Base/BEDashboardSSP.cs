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
    public class BEDashboardSSP
    {
        [DataMember]
        public List<T_MAE_ANO> l_T_Mae_Ano { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> l_T_Persona_Juridica { get; set; }

        [DataMember]
        public List<T_MAE_AERODROMO> l_T_Aerodromo { get; set; }

        [DataMember]
        public List<T_MAE_TAMANO_AVE> l_T_Mae_Tamano_Ave { get; set; }

        [DataMember]
        public List<T_MAE_AVE_OBSERVADA> l_T_Mae_Ave_Observada { get; set; }

        [DataMember]
        public List<T_MAE_AVE_GOLPEADA> l_T_Mae_Ave_Golpeada { get; set; }

        [DataMember]
        public List<T_MAE_ESPECIE_AVE> l_T_Mae_Especie_Ave { get; set; }

        [DataMember]
        public List<T_MAE_TITULO_SUCESO_NO> l_T_Titulo_Suceso { get; set; }

        [DataMember]
        public List<T_MAE_TITULO_SUCESO_NO> l_T_Titulo_Suceso_Cant { get; set; }

        [DataMember]
        public List<T_MAE_TITULO_SUCESO_NO> l_T_Sub_Titulo_Suceso { get; set; }

        [DataMember]
        public List<object> l_Objeto_Cant { get; set; }

        [DataMember]
        public object[] l_Nombres_Cant { get; set; }

        [DataMember]
        public List<object> l_Objeto { get; set; }

        [DataMember]
        public object[] l_Nombres { get; set; }

        [DataMember]
        public List<object> l_Objeto_Ano { get; set; }

        [DataMember]
        public object[] l_Nombres_Ano { get; set; }

        [DataMember]
        public List<T_GENM_SUCESO_NO> l_Suceso { get; set; }

        [DataMember]
        public List<T_GENM_SUCESO_NO> l_Suceso_Ano { get; set; }

        [DataMember]
        public string XID_ANOS { get; set; }

        [DataMember]
        public string XID_TITULOS_SUCESOS { get; set; }

        [DataMember]
        public string XID_EMPRESAS { get; set; }

        [DataMember]
        public string XID_AEROPUERTOS { get; set; }

        [DataMember]
        public string XID_TIPO_SERVICIOS { get; set; }

        [DataMember]
        public string XID_CODIGO_ATAS { get; set; }

        [DataMember]
        public string XID_FASE_VUELOS { get; set; }

        public int TOTAL { get; set; }

        public int ID_GIRO { get; set; }

        [DataMember]
        public List<object> l_Objeto_Fase_Vuelo { get; set; }

        [DataMember]
        public object[] l_Nombre_Fase_Vuelo { get; set; }

        [DataMember]
        public List<object> l_Objeto_Tipo_Servicio { get; set; }

        [DataMember]
        public object[] l_Nombre_Tipo_Servicio { get; set; }

        [DataMember]
        public List<object> l_Objeto_Codigo_Ata { get; set; }

        [DataMember]
        public object[] l_Nombre_Codigo_Ata { get; set; }

        [DataMember]
        public List<object> l_Objeto_Tamano_Ave { get; set; }

        [DataMember]
        public object[] l_Nombre_Tamano_Ave { get; set; }

        [DataMember]
        public List<object> l_Objeto_Ave_Observada { get; set; }

        [DataMember]
        public object[] l_Nombre_Ave_Observada { get; set; }

        [DataMember]
        public List<object> l_Objeto_Ave_Golpeada { get; set; }

        [DataMember]
        public object[] l_Nombre_Ave_Golpeada { get; set; }

        [DataMember]
        public List<object> l_Objeto_Especie_Ave { get; set; }

        [DataMember]
        public object[] l_Nombre_Especie_Ave { get; set; }

        [DataMember]
        public List<T_MAE_FASE_VUELO> l_T_Mae_Fase_Vuelo { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_SERVICIO_SSP> l_T_Mae_Tipo_Servicio { get; set; }

        [DataMember]
        public List<T_MAE_CODIGO_ATA> l_T_Mae_Codigo_Ata { get; set; }

    }
}
