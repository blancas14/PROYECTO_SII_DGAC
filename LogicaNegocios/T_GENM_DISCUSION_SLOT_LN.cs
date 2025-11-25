using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LogicaNegocios
{
    public class T_GENM_DISCUSION_SLOT_LN
    {
        public Dictionary<string, object> prd_insertar_discusion(T_GENM_DISCUSION_SLOT o_Discusion, XElement xDatosArchivo)
        {
            return new T_GENM_DISCUSION_SLOT_DA().prd_insertar_discusion(o_Discusion, xDatosArchivo);
        }
        public T_GENM_DISCUSION_SLOT prd_get_discusion(string Id_Discusion)
        {
            return new T_GENM_DISCUSION_SLOT_DA().prd_get_discusion(Id_Discusion);
        }
        public List<T_GENM_DISCUSION_SLOT> prd_pag_discusion(int Id_Ano, int Id_Numero, int Id_Aerolinea, int Id_Aeropuerto, int Id_Situacion, int Id_Tipo_Operacion, int Id_Temporada, string Nro_Vuelo, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_DISCUSION_SLOT_DA().prd_pag_discusion(Id_Ano, Id_Numero, Id_Aerolinea, Id_Aeropuerto, Id_Situacion, Id_Tipo_Operacion, Id_Temporada, Nro_Vuelo, NumPag, CantRegxPag);
        }
        public string prd_calcular_fecha_laboral(DateTime Fecha_Inicio_Plazo, int Dias_Plazo)
        {
            return new T_GENM_DISCUSION_SLOT_DA().prd_calcular_fecha_laboral(Fecha_Inicio_Plazo, Dias_Plazo);
        }
        public T_GENM_DISCUSION_SLOT prd_get_ocurrencia_fecha(int Id_Temporada, int Id_Aerolinea, int Id_Destino, int Id_Tipo_Operacion, string In_Nro_Vuelo)
        {
            return new T_GENM_DISCUSION_SLOT_DA().prd_get_ocurrencia_fecha(Id_Temporada, Id_Aerolinea, Id_Destino, Id_Tipo_Operacion, In_Nro_Vuelo);
        }
        public Dictionary<string, object> prd_delete_discusion(T_GENM_DISCUSION_SLOT o_Discusion)
        {
            return new T_GENM_DISCUSION_SLOT_DA().prd_delete_discusion(o_Discusion);
        }
        public List<T_GENM_DISCUSION_SLOT> prd_get_nro_discusion(int Id_Ano)
        {
            return new T_GENM_DISCUSION_SLOT_DA().prd_get_nro_discusion(Id_Ano);
        }
        public List<T_GENM_DISCUSION_SLOT> prd_rpt_discusion(int Id_Ano, int Id_Numero, int Id_Aerolinea, int Id_Aeropuerto, int Id_Situacion, int Id_Tipo_Operacion, int Id_Temporada, string Nro_Vuelo)
        {
            return new T_GENM_DISCUSION_SLOT_DA().prd_rpt_discusion(Id_Ano, Id_Numero, Id_Aerolinea, Id_Aeropuerto, Id_Situacion, Id_Tipo_Operacion, Id_Temporada, Nro_Vuelo);
        }
        public T_GENM_DISCUSION_SLOT prd_get_correo_discusion(T_GENM_DISCUSION_SLOT o_Datos)
        {
            return new T_GENM_DISCUSION_SLOT_DA().prd_get_correo_discusion(o_Datos);
        }
        public List<T_GENM_DISCUSION_SLOT> prd_get_vuelo_discusion(int Id_Temporada, int Id_Empresa, int Id_Aerodromo_Origen, int Id_Tipo_Operacion)
        {
            return new T_GENM_DISCUSION_SLOT_DA().prd_get_vuelo_discusion(Id_Temporada, Id_Empresa, Id_Aerodromo_Origen, Id_Tipo_Operacion);
        }
        public List<T_GENM_DISCUSION_SLOT> prd_get_vuelo_asig_slot(int Id_Temporada, int Id_Empresa, int Id_Aerodromo_Origen, int Id_Tipo_Operacion)
        {
            return new T_GENM_DISCUSION_SLOT_DA().prd_get_vuelo_asig_slot(Id_Temporada, Id_Empresa, Id_Aerodromo_Origen, Id_Tipo_Operacion);
        }
    }
}
