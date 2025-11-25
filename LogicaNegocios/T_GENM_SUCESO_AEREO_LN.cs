using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_SUCESO_AEREO_LN
    {
        public List<T_MAE_AERODROMO> prd_select_aerodromo()
        {
            return new T_GENM_SUCESO_AEREO_DA().prd_select_aerodromo();
        }

        public T_GENM_DIRECCION_MTC prd_get_autoridad_remitente()
        {
            return new T_GENM_SUCESO_AEREO_DA().prd_get_autoridad_remitente();
        }

        public Dictionary<string, object> prd_insert_suceso_aereo(T_GENM_SUCESO_AEREO oGenmSucesoAereo)
        {
            return new T_GENM_SUCESO_AEREO_DA().prd_insert_suceso_aereo(oGenmSucesoAereo);
        }

        public Dictionary<string, object> prd_update_suceso_aereo(T_GENM_SUCESO_AEREO oGenmSucesoAereo)
        {
            return new T_GENM_SUCESO_AEREO_DA().prd_update_suceso_aereo(oGenmSucesoAereo);
        }

        public List<T_GENM_SUCESO_AEREO> prd_search_suceso_aereo(string CODIGO_CIAA, string MATRICULA, string PROPIETARIO_AERONAVE, string FABRICANTE, string MODELO, string FECHA_LOCAL, string UBICACION, string XID_CLASIFICACION_SUCESO, string FATALIDADES, string XID_ESTADO_SUCESO, string XID_FASE_VUELO_SUCESO, string XID_TIPO_OPERACION_SUCESO, int NumPag, int CantRegxPag)
        {
            return new T_GENM_SUCESO_AEREO_DA().prd_search_suceso_aereo(
                CODIGO_CIAA,
                MATRICULA,
                PROPIETARIO_AERONAVE,
                FABRICANTE, 
                MODELO, 
                FECHA_LOCAL, 
                UBICACION,
                XID_CLASIFICACION_SUCESO,
                FATALIDADES,
                XID_ESTADO_SUCESO,
                XID_FASE_VUELO_SUCESO,
                XID_TIPO_OPERACION_SUCESO,
                NumPag,
                CantRegxPag);
        }   

        public List<T_GENM_SUCESO_AEREO> prd_select_suceso_aereo()
        {
            return new T_GENM_SUCESO_AEREO_DA().prd_select_suceso_aereo();
        }

        public T_GENM_SUCESO_AEREO prd_get_suceso_aereo(string UUID_SUCESO_AEREO)
        {
            return new T_GENM_SUCESO_AEREO_DA().prd_get_suceso_aereo(UUID_SUCESO_AEREO);
        }

        public List<T_GENM_SUCESO_AEREO> prd_select_fecha_suceso()
        {
            return new T_GENM_SUCESO_AEREO_DA().prd_select_fecha_suceso();
        }

        public List<T_GENM_SUCESO_AEREO> prd_select_ubicacion_suceso()
        {
            return new T_GENM_SUCESO_AEREO_DA().prd_select_ubicacion_suceso();
        }

        public List<T_GENM_SUCESO_AEREO> prd_select_fatalidades_suceso()
        {
            return new T_GENM_SUCESO_AEREO_DA().prd_select_fatalidades_suceso();
        }

        public List<T_GENM_SUCESO_AEREO> prd_select_estado_suceso()
        {
            return new T_GENM_SUCESO_AEREO_DA().prd_select_estado_suceso();
        }

        public T_GENM_SUCESO_AEREO Prd_Get_Datos(int ID_SUCESO_AEREO)
        {
            return new T_GENM_SUCESO_AEREO_DA().Prd_Get_Datos(ID_SUCESO_AEREO);
        }
    }
}
