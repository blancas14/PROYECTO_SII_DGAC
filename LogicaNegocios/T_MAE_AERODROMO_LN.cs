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
    public class T_MAE_AERODROMO_LN
    {
        public List<T_MAE_AERODROMO> prd_sel_pag_aerodromo (string descripcion, string txtOaci, string txtIata, string txtDepartamento, string txtProvincia, string txtDistrito, string txtPais, int NumPag = 1, int CantRegxPag = 10 )
        {
            return new T_MAE_AERODROMO_DA().prd_sel_pag_aerodromo(descripcion, txtOaci, txtIata, txtDepartamento, txtProvincia, txtDistrito, txtPais, NumPag, CantRegxPag);
        }
        public T_MAE_AERODROMO prd_sel_det_aerodromo(T_MAE_AERODROMO o_TMAE_AERODROMO)
        {
            return new T_MAE_AERODROMO_DA().prd_sel_det_aerodromo(o_TMAE_AERODROMO);
        }
        public Dictionary<string, object> prd_inserta_aerodromo(T_MAE_AERODROMO o_TMAE_AERODROMO)
        {
            return new T_MAE_AERODROMO_DA().prd_inserta_aerodromo(o_TMAE_AERODROMO);
        }
        public Dictionary<string, object> prd_actualiza_aerodromo(T_MAE_AERODROMO o_TMAE_AERODROMO)
        {
            return new T_MAE_AERODROMO_DA().prd_actualiza_aerodromo(o_TMAE_AERODROMO);
        }
        public List<T_MAE_AERODROMO> prd_sel_cb_aerodromo ()
        {
            return new T_MAE_AERODROMO_DA().prd_sel_cb_aerodromo();
        }
        public List<T_MAE_AERODROMO> prd_get_aerodromo_nav_ds(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Persona_Juridica)
        {
            return new T_MAE_AERODROMO_DA().prd_get_aerodromo_nav_ds(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Persona_Juridica);
        }
        public List<T_MAE_AERODROMO> prd_get_aero_PV_aerodro_ds(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica)
        {
            return new T_MAE_AERODROMO_DA().prd_get_aero_PV_aerodro_ds(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion, Id_Persona_Juridica);
        }
        public List<T_MAE_AERODROMO> prd_get_aerod_nav_cumpl_pv(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Persona_Juridica)
        {
            return new T_MAE_AERODROMO_DA().prd_get_aerod_nav_cumpl_pv(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Persona_Juridica);
        }
        public List<T_MAE_AERODROMO> prd_get_aerod_nav_prog_pv(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Persona_Juridica)
        {
            return new T_MAE_AERODROMO_DA().prd_get_aerod_nav_prog_pv(Id_Plan_Vigilancia, Id_Mes, Id_Giro, Id_Persona_Juridica);
        }
        /*Lista los aerodromos segun el departamento*/
        public List<T_MAE_AERODROMO> prd_sel_cb_aerodromoDep(string XID_DEPARTAMENTO)
        {
            return new T_MAE_AERODROMO_DA().prd_sel_cb_aerodromoDep(XID_DEPARTAMENTO);
        }

        /*Lista los aerodromos segun Ciudad*/
        public List<T_MAE_AERODROMO> prd_sel_cb_aerodromoCiudad(string XCIUDAD)
        {
            return new T_MAE_AERODROMO_DA().prd_sel_cb_aerodromoCiudad(XCIUDAD);
        }

        public List<T_MAE_AERODROMO> PRD_RPT_BASE_OPERACION_X_RAP(string XRAP, string In_Id_Anio, string In_Id_Mes)
        {
            return new T_MAE_AERODROMO_DA().PRD_RPT_BASE_OPERACION_X_RAP(XRAP, In_Id_Anio, In_Id_Mes);
        }

        #region MANTENIMIENTO DE AERODROMOS (NO TOCAR - SOBRE TODO TU CUCARDIÑO IVAN)
        /// <summary>
        /// Devuelve el detalle del aerodromo
        /// </summary>
        /// <param name="o_TMAE_AERODROMO"></param>
        /// <returns></returns>
        public T_MAE_AERODROMO PRD_MS_SELECT_AERODROMO(T_MAE_AERODROMO o_TMAE_AERODROMO)
        {
            return new T_MAE_AERODROMO_DA().PRD_MS_SELECT_AERODROMO(o_TMAE_AERODROMO);
        }

        /// <summary>
        /// Inserta un aerodromo nacional (PERÚ)
        /// </summary>
        /// <param name="o_TMAE_AERODROMO"></param>
        /// <returns></returns>
        public Dictionary<string, object> PRD_INSERTA_AERODROMO_NAC(T_MAE_AERODROMO o_TMAE_AERODROMO, XElement lPista, XElement LDistancia, XElement LAyuda, XElement LPlataforma, XElement LRodaje, XElement xEleSeccion)
        {
            return new T_MAE_AERODROMO_DA().PRD_INSERTA_AERODROMO_NAC(o_TMAE_AERODROMO, lPista, LDistancia, LAyuda, LPlataforma, LRodaje, xEleSeccion);
        }

        /// <summary>
        /// Actualiza un aeródromo Nacional
        /// </summary>
        /// <param name="o_TMAE_AERODROMO"></param>
        /// <returns></returns>
        public Dictionary<string, object> PRD_ACTUALIZA_AERODROMO_NAC(T_MAE_AERODROMO o_TMAE_AERODROMO, XElement lPista, XElement LDistancia, XElement LAyuda, XElement LPlataforma, XElement LRodaje, XElement xEleSeccion)
        {
            return new T_MAE_AERODROMO_DA().PRD_ACTUALIZA_AERODROMO_NAC(o_TMAE_AERODROMO, lPista, LDistancia, LAyuda, LPlataforma, LRodaje, xEleSeccion);
        }

        public List<T_GENM_PISTA_CARACTERISTICA> PRD_SELECT_PISTA_CARAC(string XAERODROMO)
        {
            return new T_MAE_AERODROMO_DA().PRD_SELECT_PISTA_CARAC(XAERODROMO);
        }
        public List<T_GENM_PISTA_DISTANCIA> PRD_SELECT_PISTA_DISTANCIA(string XAERODROMO)
        {
            return new T_MAE_AERODROMO_DA().PRD_SELECT_PISTA_DISTANCIA(XAERODROMO);
        }
        public List<T_GENM_RADIOAYUDA_NAV> PRD_SELECT_AYUDA_AEROD(string XAERODROMO)
        {
            return new T_MAE_AERODROMO_DA().PRD_SELECT_AYUDA_AEROD(XAERODROMO);
        }
        public Dictionary<string, object> PRD_INSERT_SERVICIOS_AYUDA(T_MAE_AERODROMO o_TMAE_AERODROMO, XElement lServicio, string tipo)
        {
            return new T_MAE_AERODROMO_DA().PRD_INSERT_SERVICIOS_AYUDA(o_TMAE_AERODROMO, lServicio, tipo);
        }
        public List<T_GENM_TIPO_SERVICIO_AYUDA> PRD_SELECT_SERVICIO_AYUDA(string XAERODROMO, char Tipo)
        {
            return new T_MAE_AERODROMO_DA().PRD_SELECT_SERVICIO_AYUDA(XAERODROMO, Tipo);
        }

        public List<T_MAE_AERODROMO> PRD_PAG_AERODROMO_NAC_INT(string descripcion, string txtOaci, string txtIata, string txtDepartamento, string txtProvincia, string txtDistrito, string txtPais,string XTIPOAERODROMO,bool FLG_ESTADO, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_AERODROMO_DA().PRD_PAG_AERODROMO_NAC_INT(descripcion, txtOaci, txtIata, txtDepartamento, txtProvincia, txtDistrito, txtPais, XTIPOAERODROMO, FLG_ESTADO, NumPag, CantRegxPag);
        }

        public List<T_MAE_AERODROMO> prd_sel_pag_aerodromoInt(string descripcion, string txtOaci, string txtIata, string txtDepartamento, string txtProvincia, string txtDistrito, string txtPais, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_AERODROMO_DA().prd_sel_pag_aerodromoInt(descripcion, txtOaci, txtIata, txtDepartamento, txtProvincia, txtDistrito, txtPais, NumPag, CantRegxPag);
        }

        public Dictionary<string, object> prd_inserta_aerodromoInt(T_MAE_AERODROMO o_TMAE_AERODROMO)
        {
            return new T_MAE_AERODROMO_DA().prd_inserta_aerodromoInt(o_TMAE_AERODROMO);
        }
        public Dictionary<string, object> prd_actualiza_aerodromoInt(T_MAE_AERODROMO o_TMAE_AERODROMO)
        {
            return new T_MAE_AERODROMO_DA().prd_actualiza_aerodromoInt(o_TMAE_AERODROMO);
        }

        public List<T_GEND_PLATAFORMA_AERODROMO> PRD_SELECT_PLATAFORMA_AEROD(string XAERODROMO)
        {
            return new T_MAE_AERODROMO_DA().PRD_SELECT_PLATAFORMA_AEROD(XAERODROMO);
        }
        public List<T_GEND_CALLE_AERODROMO> PRD_SELECT_RODAJE_AEROD(string XAERODROMO)
        {
            return new T_MAE_AERODROMO_DA().PRD_SELECT_RODAJE_AEROD(XAERODROMO);
        }
        public List<T_GEND_LUZ_APROX_AERODROMO> PRD_SELECT_LUZ_APROX_AEROD(string XAERODROMO)
        {
            return new T_MAE_AERODROMO_DA().PRD_SELECT_LUZ_APROX_AEROD(XAERODROMO);
        }

        public Dictionary<string, object> PRD_INSERT_LUZ_APROX_AEROD(T_MAE_AERODROMO o_TMAE_AERODROMO, XElement lLuzAprox, string tipo)
        {
            return new T_MAE_AERODROMO_DA().PRD_INSERT_LUZ_APROX_AEROD(o_TMAE_AERODROMO, lLuzAprox, tipo);
        }

        #endregion

        public List<T_MAE_AERODROMO> prd_listar_aerodromo_amb(string In_Persona_Juridica)
        {
            return new T_MAE_AERODROMO_DA().prd_listar_aerodromo_amb(In_Persona_Juridica);
        }
        public T_MAE_AERODROMO prd_get_operador_aerodromo(string In_Aerodromo)
        {
            return new T_MAE_AERODROMO_DA().prd_get_operador_aerodromo(In_Aerodromo);
        }
        public List<T_MAE_AERODROMO> Prd_Obtener_Lista_Designador_OACI_WCF(string tipoBusqueda)
        {
            return new T_MAE_AERODROMO_DA().Prd_Obtener_Lista_Designador_OACI_WCF(tipoBusqueda);
        }
        public List<T_MAE_AERODROMO> prd_select_aeropuerto()
        {
            return new T_MAE_AERODROMO_DA().prd_select_aeropuerto();
        }
        public List<T_MAE_AERODROMO> prd_get_aeropuerto_discusion(int Id_Temporada, int Id_Empresa)
        {
            return new T_MAE_AERODROMO_DA().prd_get_aeropuerto_discusion(Id_Temporada, Id_Empresa);
        }
        public List<T_MAE_AERODROMO> prd_get_aeropuerto_asig_slot(int Id_Temporada, int Id_Empresa)
        {
            return new T_MAE_AERODROMO_DA().prd_get_aeropuerto_asig_slot(Id_Temporada, Id_Empresa);
        }
    }
}
