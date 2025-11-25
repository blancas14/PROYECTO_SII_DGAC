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
    public class T_GENM_SUCESO_NO_LN
    {
        public T_GENM_SUCESO_NO prd_get_datos_operaciones(int Id_Empresa, int Id_Tipo, int Id_Suceso_NO)
        {
            return new T_GENM_SUCESO_NO_DA().prd_get_datos_operaciones(Id_Empresa, Id_Tipo, Id_Suceso_NO);
        }
        public T_GENM_SUCESO_NO prd_get_datos_aga(T_GENM_SUCESO_NO Suceso_NO)
        {
            return new T_GENM_SUCESO_NO_DA().prd_get_datos_aga(Suceso_NO);
        }
        
        public T_GENM_SUCESO_NO prd_get_datos_ibis(int Id_Empresa, int Id_Tipo, int Id_Suceso_NO)
        {
            return new T_GENM_SUCESO_NO_DA().prd_get_datos_ibis(Id_Empresa, Id_Tipo, Id_Suceso_NO);
        }

        public T_GENM_SUCESO_NO prd_get_datos_nav(int Id_Empresa, int Id_Tipo, int Id_Suceso_NO)
        {
            return new T_GENM_SUCESO_NO_DA().prd_get_datos_nav(Id_Empresa, Id_Tipo, Id_Suceso_NO);
        }

        public Dictionary<string, object> prd_insertar_ops_no(T_GENM_SUCESO_NO o_SUCESO_NO,  XElement xEleDatosBasico, XElement xEleDatosAmbientales)
        {
            return new T_GENM_SUCESO_NO_DA().prd_insertar_ops_no(o_SUCESO_NO, xEleDatosBasico, xEleDatosAmbientales);
        }

        public Dictionary<string, object> prd_insertar_aga_no(T_GENM_SUCESO_NO o_SUCESO_NO, XElement xEleDatosBasico, XElement xEleVehiculo, XElement xEleTitulo)
        {
            return new T_GENM_SUCESO_NO_DA().prd_insertar_aga_no(o_SUCESO_NO, xEleDatosBasico, xEleVehiculo, xEleTitulo);
        }
        public Dictionary<string, object> prd_insertar_ibis_no(T_GENM_SUCESO_NO o_SUCESO_NO, XElement xEleAves, XElement xEleAfectacion, XElement xEleParteAeronave, XElement xEleConsecuencia, XElement xEleDatosBasico, XElement xEleDatosMotor, XElement xEleDatosAmbientales)
        {
            return new T_GENM_SUCESO_NO_DA().prd_insertar_ibis_no(o_SUCESO_NO, xEleAves, xEleAfectacion, xEleParteAeronave, xEleConsecuencia, xEleDatosBasico, xEleDatosMotor, xEleDatosAmbientales);
        }
        public Dictionary<string, object> prd_insertar_nav_no(T_GENM_SUCESO_NO o_SUCESO_NO, XElement xEleAerodromo, XElement xEleNotificador, XElement xEleDatosBasico)
        {
            return new T_GENM_SUCESO_NO_DA().prd_insertar_nav_no(o_SUCESO_NO, xEleAerodromo, xEleNotificador, xEleDatosBasico);
        }
        public T_GENM_SUCESO_NO prd_get_datos_ids(int Id_Empresa, int Id_Tipo, int Id_Suceso_NO, int Id_Giro)
        {
            return new T_GENM_SUCESO_NO_DA().prd_get_datos_ids(Id_Empresa, Id_Tipo, Id_Suceso_NO, Id_Giro);
        }
        public bool prd_validando_tablas(string NOMBRE_TABLA, string NOMBRE_CAMPO, int VALOR)
        {
            return new T_GENM_SUCESO_NO_DA().prd_validando_tablas(NOMBRE_TABLA, NOMBRE_CAMPO, VALOR);
        }
        public T_GENM_SUCESO_NO prd_get_data_archivo(int Id_Persona_Juridica, int Id_Tipo_Suceso)
        {
            return new T_GENM_SUCESO_NO_DA().prd_get_data_archivo(Id_Persona_Juridica, Id_Tipo_Suceso);
        }
        public Dictionary<string, object> prd_insertar_datos_ops(T_GENM_SUCESO_NO o_SUCESO_NO, XElement xEleDatosBasico, XElement xEleDatosAmbientales)
        {
            return new T_GENM_SUCESO_NO_DA().prd_insertar_datos_ops(o_SUCESO_NO, xEleDatosBasico, xEleDatosAmbientales);
        }
        public List<T_GENM_SUCESO_NO> prd_pag_suceso_no(int Id_Persona_Juridica, int Id_Tipo_Suceso, string str_fec_ini, string str_fec_fin, int page = 1, int pageSize = 10)
        {
            return new T_GENM_SUCESO_NO_DA().prd_pag_suceso_no(Id_Persona_Juridica, Id_Tipo_Suceso, str_fec_ini, str_fec_fin, page, pageSize);
        }
        public Dictionary<string, object> prd_update_ops_no(T_GENM_SUCESO_NO o_SUCESO_NO, XElement xEleDatosBasico, XElement xEleDatosAmbientales)
        {
            return new T_GENM_SUCESO_NO_DA().prd_update_ops_no(o_SUCESO_NO, xEleDatosBasico, xEleDatosAmbientales);
        }
        public bool prd_valida_matricula(string Matricula, int Id_Persona_Juridica, string Flg_Condicion)
        {
            return new T_GENM_SUCESO_NO_DA().prd_valida_matricula(Matricula, Id_Persona_Juridica, Flg_Condicion);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_listar_empresa()
        {
            return new T_GENM_SUCESO_NO_DA().prd_listar_empresa();
        }
        public List<T_GENM_SUCESO_NO> prd_rpt_suceso_no(int Id_Persona_Juridica, int Id_Tipo_Suceso, string str_fec_ini, string str_fec_fin, bool tiporeporte)
        {
            return new T_GENM_SUCESO_NO_DA().prd_rpt_suceso_no(Id_Persona_Juridica, Id_Tipo_Suceso, str_fec_ini, str_fec_fin, tiporeporte);
        }
        public Dictionary<string, object> prd_baja_suceso_no(T_GENM_SUCESO_NO o_Suceso)
        {
            return new T_GENM_SUCESO_NO_DA().prd_baja_suceso_no(o_Suceso);
        }
        public T_GENM_SUCESO_NO prd_get_parque_aero_no(string Id_Aeronave)
        {
            return new T_GENM_SUCESO_NO_DA().prd_get_parque_aero_no(Id_Aeronave);
        }
        public Dictionary<string, object> prd_insertar_ids_no(T_GENM_SUCESO_NO o_SUCESO_NO, XElement xEleDatosBasico, XElement xEleDatosMotor, XElement xEleDatosHelice, XElement xEleDatosHelicoptero, XElement xEleDatosFalla, XElement xEleCorrectiva, XElement xEleComponente, XElement xEleCondicion, XElement xElePreventiva, XElement xEleRotorPrincipal, XElement xEleRotorCola, XElement xEleFaseSuceso, XElement xEleNaturaleza)
        {
            return new T_GENM_SUCESO_NO_DA().prd_insertar_ids_no(o_SUCESO_NO, xEleDatosBasico, xEleDatosMotor, xEleDatosHelice, xEleDatosHelicoptero, xEleDatosFalla, xEleCorrectiva, xEleComponente, xEleCondicion, xElePreventiva, xEleRotorPrincipal, xEleRotorCola, xEleFaseSuceso, xEleNaturaleza);
        }
        public Dictionary<string, object> prd_update_ids_no(T_GENM_SUCESO_NO o_SUCESO_NO, XElement xEleDatosBasico, XElement xEleDatosMotor, XElement xEleDatosHelice, XElement xEleDatosHelicoptero, XElement xEleDatosFalla, XElement xEleCorrectiva, XElement xEleComponente, XElement xEleCondicion, XElement xElePreventiva, XElement xEleRotorPrincipal, XElement xEleRotorCola, XElement xEleFaseSuceso, XElement xEleNaturaleza)
        {
            return new T_GENM_SUCESO_NO_DA().prd_update_ids_no(o_SUCESO_NO, xEleDatosBasico, xEleDatosMotor, xEleDatosHelice, xEleDatosHelicoptero, xEleDatosFalla, xEleCorrectiva, xEleComponente, xEleCondicion, xElePreventiva, xEleRotorPrincipal, xEleRotorCola, xEleFaseSuceso, xEleNaturaleza);
        }
        public T_GENM_SUCESO_NO prd_get_datos_aero_no(string Id_Suceso, string Index, string Flg_Matricula, string Matricula)
        {
            return new T_GENM_SUCESO_NO_DA().prd_get_datos_aero_no(Id_Suceso, Index, Flg_Matricula, Matricula);
        }
        public Dictionary<string, object> prd_baja_suceso_ids_no(T_GENM_SUCESO_NO o_Suceso)
        {
            return new T_GENM_SUCESO_NO_DA().prd_baja_suceso_no(o_Suceso);
        }
        public bool prd_valida_serie_motor(string Matricula, string Serie, int Id_Persona_Juridica, string Flg_Condicion)
        {
            return new T_GENM_SUCESO_NO_DA().prd_valida_serie_motor(Matricula, Serie, Id_Persona_Juridica, Flg_Condicion);
        }
        public bool prd_valid_serie_helice(string Matricula, string Serie, int Id_Persona_Juridica, string Flg_Condicion)
        {
            return new T_GENM_SUCESO_NO_DA().prd_valid_serie_helice(Matricula, Serie, Id_Persona_Juridica, Flg_Condicion);
        }
        public bool prd_valid_serie_helicop(string Matricula, string Serie, int Id_Persona_Juridica, string Flg_Condicion)
        {
            return new T_GENM_SUCESO_NO_DA().prd_valid_serie_helicop(Matricula, Serie, Id_Persona_Juridica, Flg_Condicion);
        }
        public Dictionary<string, object> prd_insertar_masivo_ops(XElement xEleDatosSuceso, XElement xEleDatosBasico, XElement xEleDatosAmbientales)
        {
            return new T_GENM_SUCESO_NO_DA().prd_insertar_masivo_ops(xEleDatosSuceso, xEleDatosBasico, xEleDatosAmbientales);
        }
        public bool prd_validando_titulo(string NOMBRE_TABLA, string NOMBRE_CAMPO, int VALOR)
        {
            return new T_GENM_SUCESO_NO_DA().prd_validando_titulo(NOMBRE_TABLA, NOMBRE_CAMPO, VALOR);
        }
        public Dictionary<string, object> prd_update_aga_no(T_GENM_SUCESO_NO o_SUCESO_NO, XElement xEleDatosBasico, XElement xEleVehiculo, XElement xEleTitulo)
        {
            return new T_GENM_SUCESO_NO_DA().prd_update_aga_no(o_SUCESO_NO, xEleDatosBasico, xEleVehiculo, xEleTitulo);
        }
        public Dictionary<string, object> prd_baja_suceso_aga_no(T_GENM_SUCESO_NO o_Suceso)
        {
            return new T_GENM_SUCESO_NO_DA().prd_baja_suceso_aga_no(o_Suceso);
        }
        public Dictionary<string, object> prd_update_nav_no(T_GENM_SUCESO_NO o_SUCESO_NO, XElement xEleAerodromo, XElement xEleNotificador, XElement xEleDatosBasico)
        {
            return new T_GENM_SUCESO_NO_DA().prd_update_nav_no(o_SUCESO_NO, xEleAerodromo, xEleNotificador, xEleDatosBasico);
        }
        public Dictionary<string, object> prd_baja_suceso_nav_no(T_GENM_SUCESO_NO o_Suceso)
        {
            return new T_GENM_SUCESO_NO_DA().prd_baja_suceso_nav_no(o_Suceso);
        }
        public Dictionary<string, object> prd_envio_suceso_no(T_GENM_SUCESO_NO o_Suceso)
        {
            return new T_GENM_SUCESO_NO_DA().prd_envio_suceso_no(o_Suceso);
        }
        public List<T_GENM_SUCESO_NO> prd_pag_admin_suceso_no(int Id_Persona_Juridica, int Id_Tipo_Suceso, string str_fec_ini, string str_fec_fin, int page = 1, int pageSize = 10)
        {
            return new T_GENM_SUCESO_NO_DA().prd_pag_admin_suceso_no(Id_Persona_Juridica, Id_Tipo_Suceso, str_fec_ini, str_fec_fin, page, pageSize);
        }
        public T_GENM_SUCESO_NO prd_rpt_suceso_aga(int Id_Persona_Juridica, int Id_Tipo_Suceso, string str_fec_ini, string str_fec_fin, bool tiporeporte)
        {
            return new T_GENM_SUCESO_NO_DA().prd_rpt_suceso_aga(Id_Persona_Juridica, Id_Tipo_Suceso, str_fec_ini, str_fec_fin, tiporeporte);
        }
        public T_GENM_SUCESO_NO prd_rpt_suceso_nav(int Id_Persona_Juridica, int Id_Tipo_Suceso, string str_fec_ini, string str_fec_fin, bool tiporeporte)
        {
            return new T_GENM_SUCESO_NO_DA().prd_rpt_suceso_nav(Id_Persona_Juridica, Id_Tipo_Suceso, str_fec_ini, str_fec_fin, tiporeporte);
        }
        public T_GENM_SUCESO_NO prd_rpt_suceso_ids(int Id_Persona_Juridica, int Id_Tipo_Suceso, string str_fec_ini, string str_fec_fin, bool tiporeporte)
        {
            return new T_GENM_SUCESO_NO_DA().prd_rpt_suceso_ids(Id_Persona_Juridica, Id_Tipo_Suceso, str_fec_ini, str_fec_fin, tiporeporte);
        }
        public T_GENM_SUCESO_NO prd_rpt_suceso_ibis(int Id_Persona_Juridica, int Id_Tipo_Suceso, string str_fec_ini, string str_fec_fin, bool tiporeporte)
        {
            return new T_GENM_SUCESO_NO_DA().prd_rpt_suceso_ibis(Id_Persona_Juridica, Id_Tipo_Suceso, str_fec_ini, str_fec_fin, tiporeporte);
        }
        public Dictionary<string, object> prd_update_ibis_no(T_GENM_SUCESO_NO o_SUCESO_NO, XElement xEleAves, XElement xEleAfectacion, XElement xEleParteAeronave, XElement xEleConsecuencia, XElement xEleDatosBasico, XElement xEleDatosMotor, XElement xEleDatosAmbientales)
        {
            return new T_GENM_SUCESO_NO_DA().prd_update_ibis_no(o_SUCESO_NO, xEleAves, xEleAfectacion, xEleParteAeronave, xEleConsecuencia, xEleDatosBasico, xEleDatosMotor, xEleDatosAmbientales);
        }
        public Dictionary<string, object> prd_baja_suceso_ibis(T_GENM_SUCESO_NO o_Suceso)
        {
            return new T_GENM_SUCESO_NO_DA().prd_baja_suceso_ibis(o_Suceso);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_listar_empresa_lider(int In_Id_Tipo_Suceso, int In_Flg_Enviado)
        {
            return new T_GENM_SUCESO_NO_DA().prd_listar_empresa_lider(In_Id_Tipo_Suceso, In_Flg_Enviado);
        }
        public T_GENM_SUCESO_NO prd_get_suceso_ibis_aga(string Id_Notificacion)
        {
            return new T_GENM_SUCESO_NO_DA().prd_get_suceso_ibis_aga(Id_Notificacion);
        }
        public List<T_GENM_SUCESO_NO> prd_get_codigo_suceso(int Id_Persona_Juridica, int Id_Tipo_Suceso, int Id_Anio)
        {
            return new T_GENM_SUCESO_NO_DA().prd_get_codigo_suceso(Id_Persona_Juridica, Id_Tipo_Suceso, Id_Anio);
        }
        public List<T_GENM_SUCESO_NO> prd_get_codigo_suceso_aga(int Id_Persona_Juridica, int Id_Tipo_Suceso, int Id_Anio, int Id_Titulo_Suceso)
        {
            return new T_GENM_SUCESO_NO_DA().prd_get_codigo_suceso_aga(Id_Persona_Juridica, Id_Tipo_Suceso, Id_Anio, Id_Titulo_Suceso);
        }
        public List<T_MAE_ANO> prd_listar_ano_suceso(int Id_Persona_Juridica, int Id_Tipo_Suceso)
        {
            return new T_GENM_SUCESO_NO_DA().prd_listar_ano_suceso(Id_Persona_Juridica, Id_Tipo_Suceso);
        }
        public Dictionary<string, object> prd_bandeja_correo_no(T_GENM_SUCESO_NO objSuceso)
        {
            return new T_GENM_SUCESO_NO_DA().prd_bandeja_correo_no(objSuceso);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_listar_empresa_rai()
        {
            return new T_GENM_SUCESO_NO_DA().prd_listar_empresa_rai();
        }
        public List<T_MAE_ANO> prd_get_anio_rai(int Id_Persona_Juridica)
        {
            return new T_GENM_SUCESO_NO_DA().prd_get_anio_rai(Id_Persona_Juridica);
        }
        public List<T_GENM_SUCESO_NO> prd_get_codigo_rai(int Id_Persona_Juridica, int Id_Ano, string Id_Taxanomia)
        {
            return new T_GENM_SUCESO_NO_DA().prd_get_codigo_rai(Id_Persona_Juridica, Id_Ano, Id_Taxanomia);
        }
    }
}
