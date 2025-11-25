using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_CONSOLIDADO_PI_DA : BaseConexion
    {
        public List<T_GENM_CONSOLIDADO_PI> prd_select_proyecto_infra()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_select_consolidado_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("Out_Cur_Consolidado_PI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CONSOLIDADO_PI> lGenmConsolidadoPI = new List<T_GENM_CONSOLIDADO_PI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oGenmConsolidadoPI = new T_GENM_CONSOLIDADO_PI();
                        oGenmConsolidadoPI.ID_CONSOLIDADO_PI = Convert.ToInt32(dr["ID_CONSOLIDADO_PI"]);
                        oGenmConsolidadoPI.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oGenmConsolidadoPI.ESTADO = DataUtil.ObjectToString(dr["ESTADO"]);
                        lGenmConsolidadoPI.Add(oGenmConsolidadoPI);
                    }

                    cn.Close();
                    return lGenmConsolidadoPI;
                }
            }
        }

        public List<T_GENM_USUARIO> prd_select_registradores()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_select_registradores", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_USUARIO> lGenmUsuario = new List<T_GENM_USUARIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oGenmUsuario = new T_GENM_USUARIO();
                        oGenmUsuario.ID_USUARIO = Convert.ToInt32(dr["ID_USUARIO"]);
                        oGenmUsuario.FULLNAME_PERSONA_NATURAL = DataUtil.ObjectToString(dr["FULLNAME_PERSONA_NATURAL"]);
                        lGenmUsuario.Add(oGenmUsuario);
                    }

                    cn.Close();
                    return lGenmUsuario;
                }
            }
        }

        public List<T_GENM_TRABAJADOR> prd_select_responsables()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_select_responsables", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TRABAJADOR> lGenmTrabajador = new List<T_GENM_TRABAJADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oGenmTrabajador = new T_GENM_TRABAJADOR();
                        oGenmTrabajador.ID_TRABAJADOR = Convert.ToInt32(dr["ID_TRABAJADOR"]);
                        oGenmTrabajador.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        lGenmTrabajador.Add(oGenmTrabajador);
                    }

                    cn.Close();
                    return lGenmTrabajador;
                }
            }
        }

        public List<T_GENM_TRABAJADOR> prd_select_evaluadores()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_select_evaluadores", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TRABAJADOR> lGenmTrabajador = new List<T_GENM_TRABAJADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oGenmTrabajador = new T_GENM_TRABAJADOR();
                        oGenmTrabajador.ID_TRABAJADOR = Convert.ToInt32(dr["ID_TRABAJADOR"]);
                        oGenmTrabajador.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        lGenmTrabajador.Add(oGenmTrabajador);
                    }

                    cn.Close();
                    return lGenmTrabajador;
                }
            }
        }

        public List<T_MAE_AERODROMO> prd_select_aerodromo(string ID_DEPARTAMENTO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_select_aerodromo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_DEPARTAMENTO;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_AERODROMO> lMaeAerodromo = new List<T_MAE_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oMaeAerodromo = new T_MAE_AERODROMO();
                        oMaeAerodromo.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        oMaeAerodromo.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        lMaeAerodromo.Add(oMaeAerodromo);
                    }

                    cn.Close();
                    return lMaeAerodromo;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_select_explotador_aerodromo(int ID_AERODROMO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_select_expl_aerodromo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = ID_AERODROMO;
                    cmd.Parameters.Add("Out_Cur_Explotador_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> lGenmPersonaJuridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oGenmPersonaJuridica = new T_GENM_PERSONA_JURIDICA();
                        oGenmPersonaJuridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        oGenmPersonaJuridica.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]);
                        lGenmPersonaJuridica.Add(oGenmPersonaJuridica);
                    }

                    cn.Close();
                    return lGenmPersonaJuridica;
                }
            }
        }

        public List<T_GENM_CONSOLIDADO_PI> prd_consolidado_proyecto_infra(string IDS_CONSOLIDADO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_consolidado_proyecto_infra", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Ids_Consolidado", OracleDbType.Varchar2, ParameterDirection.Input).Value = IDS_CONSOLIDADO;
                    cmd.Parameters.Add("Out_Cur_Consolidado_PI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Actividad_PI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CONSOLIDADO_PI> lGenmConsolidadoPI = new List<T_GENM_CONSOLIDADO_PI>();
                    List<T_GENM_ACTIVIDAD_PI> lGenmActividadPI = new List<T_GENM_ACTIVIDAD_PI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oGenmConsolidadoPI = new T_GENM_CONSOLIDADO_PI();
                        oGenmConsolidadoPI.ID_CONSOLIDADO_PI = Convert.ToInt32(dr["ID_CONSOLIDADO_PI"]);
                        oGenmConsolidadoPI.NOMBRE = DataUtil.ObjectToString(dr["NOMBRE"]);
                        oGenmConsolidadoPI.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oGenmConsolidadoPI.RESPONSABLE = DataUtil.ObjectToString(dr["RESPONSABLE"]);
                        oGenmConsolidadoPI.REGION = DataUtil.ObjectToString(dr["REGION"]);
                        oGenmConsolidadoPI.MACROREGION = DataUtil.ObjectToString(dr["MACROREGION"]);
                        oGenmConsolidadoPI.NUMERO = Convert.ToInt32(dr["NUMERO"]);
                        oGenmConsolidadoPI.FECHA_INICIO = DataUtil.DateToStrDMY(dr["FECHA_INICIO"]);
                        oGenmConsolidadoPI.FECHA_FINAL = DataUtil.DateToStrDMY(dr["FECHA_FINAL"]);
                        oGenmConsolidadoPI.INVERSION = DataUtil.ObjectToDecimal(dr["INVERSION"]);

                        lGenmConsolidadoPI.Add(oGenmConsolidadoPI);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        var oGenmActividadPI = new T_GENM_ACTIVIDAD_PI();
                        oGenmActividadPI.ID_ACTIVIDAD_PI = Convert.ToInt32(dr["ID_ACTIVIDAD_PI"]);
                        oGenmActividadPI.ID_CONSOLIDADO_PI = Convert.ToInt32(dr["ID_CONSOLIDADO_PI"]);
                        oGenmActividadPI.CODIGO = DataUtil.ObjectToString(dr["CODIGO"]);
                        oGenmActividadPI.NOMBRE = DataUtil.ObjectToString(dr["NOMBRE"]);
                        oGenmActividadPI.NIVEL = DataUtil.ObjectToInt32(dr["NIVEL"]);
                        oGenmActividadPI.FECHA_INICIO = DataUtil.ObjectToString(dr["FECHA_INICIO"]);
                        oGenmActividadPI.FLG_FEC_INI_HITO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_FEC_INI_HITO"]));
                        oGenmActividadPI.FECHA_FINAL = DataUtil.ObjectToString(dr["FECHA_FINAL"]);
                        oGenmActividadPI.FLG_FEC_FIN_HITO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_FEC_FIN_HITO"]));
                        oGenmActividadPI.DURACION = DataUtil.ObjectToInt32(dr["DURACION"]);
                        oGenmActividadPI.PROGRESO = DataUtil.ObjectToInt32(dr["PROGRESO"]);
                        oGenmActividadPI.DEPENDE = DataUtil.ObjectToString(dr["DEPENDE"]);
                        oGenmActividadPI.ESTADO = DataUtil.ObjectToString(dr["ESTADO"]);
                        oGenmActividadPI.RELEVANCIA = DataUtil.ObjectToInt32(dr["RELEVANCIA"]);
                        oGenmActividadPI.P_ID_ACTIVIDAD_PI = DataUtil.ObjectToInt32(dr["P_ID_ACTIVIDAD_PI"]);
                        oGenmActividadPI.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oGenmActividadPI.POSICION = DataUtil.ObjectToInt32(dr["POSICION"]);
                        oGenmActividadPI.PORCENTAJE = DataUtil.ObjectToDouble(dr["PORCENTAJE"]);
                        oGenmActividadPI.PRECEDENCIA = DataUtil.ObjectToString(dr["PRECEDENCIA"]);

                        lGenmActividadPI.Add(oGenmActividadPI);
                    }

                    foreach (var proyecto in lGenmConsolidadoPI)
                    {
                        proyecto.lGenmActividadPI = lGenmActividadPI
                            .Where(o => o.ID_CONSOLIDADO_PI == proyecto.ID_CONSOLIDADO_PI)
                            .ToList();
                    }

                    cn.Close();
                    return lGenmConsolidadoPI;
                }
            }
        }

        public List<T_GENM_CONSOLIDADO_PI> prd_pagina_proyecto_infra(T_GENM_CONSOLIDADO_PI sConsolidadoPI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_pagina_consolidado_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = sConsolidadoPI.NOMBRE;
                    cmd.Parameters.Add("In_Id_Prioridad_PI", OracleDbType.Int32, ParameterDirection.Input).Value = sConsolidadoPI.ID_PRIORIDAD_PI;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = sConsolidadoPI.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = sConsolidadoPI.ID_TRABAJADOR;
                    cmd.Parameters.Add("Out_Cur_Consolidado_PI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = sConsolidadoPI.CantRegxPag;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = sConsolidadoPI.Pagina;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CONSOLIDADO_PI> lGenmConsolidadoPI = new List<T_GENM_CONSOLIDADO_PI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CONSOLIDADO_PI oGenmConsolidadoPI = new T_GENM_CONSOLIDADO_PI();
                        oGenmConsolidadoPI.ID_CONSOLIDADO_PI = Convert.ToInt32(dr["ID_CONSOLIDADO_PI"]);
                        oGenmConsolidadoPI.NOMBRE = DataUtil.ObjectToString(dr["NOMBRE"]);
                        oGenmConsolidadoPI.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oGenmConsolidadoPI.ESTADO = DataUtil.ObjectToString(dr["ESTADO"]);
                        oGenmConsolidadoPI.USUARIO = DataUtil.ObjectToString(dr["USUARIO"]);
                        oGenmConsolidadoPI.RESPONSABLE = DataUtil.ObjectToString(dr["RESPONSABLE"]);
                        oGenmConsolidadoPI.EVALUADOR = DataUtil.ObjectToString(dr["EVALUADOR"]);
                        oGenmConsolidadoPI.REGION = DataUtil.ObjectToString(dr["REGION"]);
                        oGenmConsolidadoPI.MACROREGION = DataUtil.ObjectToString(dr["MACROREGION"]);
                        oGenmConsolidadoPI.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        oGenmConsolidadoPI.FECHA_INICIO = DataUtil.ObjectToString(dr["FECHA_INICIO"]);
                        oGenmConsolidadoPI.FECHA_FINAL = DataUtil.ObjectToString(dr["FECHA_FINAL"]);
                        oGenmConsolidadoPI.ID_PRIORIDAD_PI = DataUtil.ObjectToInt32(dr["ID_PRIORIDAD_PI"]);
                        oGenmConsolidadoPI.PRIORIDAD = DataUtil.ObjectToString(dr["PRIORIDAD"]);
                        oGenmConsolidadoPI.VERSION = DataUtil.ObjectToInt32(dr["VERSION"]);
                        oGenmConsolidadoPI.ID_AERODROMO = DataUtil.ObjectToInt32(dr["ID_AERODROMO"]);
                        oGenmConsolidadoPI.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        oGenmConsolidadoPI.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString());
                        lGenmConsolidadoPI.Add(oGenmConsolidadoPI);
                    }

                    cn.Close();
                    return lGenmConsolidadoPI;
                }
            }
        }

        public List<T_GENM_CONSOLIDADO_PI> prd_pagina_proyecto_infra_admin(T_GENM_CONSOLIDADO_PI sConsolidadoPI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_pag_admin_consolidado_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = sConsolidadoPI.NOMBRE;
                    cmd.Parameters.Add("In_Id_Prioridad_PI", OracleDbType.Int32, ParameterDirection.Input).Value = sConsolidadoPI.ID_PRIORIDAD_PI;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = sConsolidadoPI.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = sConsolidadoPI.ID_TRABAJADOR;
                    cmd.Parameters.Add("In_Id_Evaluador", OracleDbType.Int32, ParameterDirection.Input).Value = sConsolidadoPI.ID_EVALUADOR;
                    cmd.Parameters.Add("Out_Cur_Consolidado_PI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = sConsolidadoPI.CantRegxPag;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = sConsolidadoPI.Pagina;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CONSOLIDADO_PI> lGenmConsolidadoPI = new List<T_GENM_CONSOLIDADO_PI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CONSOLIDADO_PI oGenmConsolidadoPI = new T_GENM_CONSOLIDADO_PI();
                        oGenmConsolidadoPI.ID_CONSOLIDADO_PI = Convert.ToInt32(dr["ID_CONSOLIDADO_PI"]);
                        oGenmConsolidadoPI.NOMBRE = DataUtil.ObjectToString(dr["NOMBRE"]);
                        oGenmConsolidadoPI.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oGenmConsolidadoPI.ESTADO = DataUtil.ObjectToString(dr["ESTADO"]);
                        oGenmConsolidadoPI.USUARIO = DataUtil.ObjectToString(dr["USUARIO"]);
                        oGenmConsolidadoPI.RESPONSABLE = DataUtil.ObjectToString(dr["RESPONSABLE"]);
                        oGenmConsolidadoPI.EVALUADOR = DataUtil.ObjectToString(dr["EVALUADOR"]);
                        oGenmConsolidadoPI.REGION = DataUtil.ObjectToString(dr["REGION"]);
                        oGenmConsolidadoPI.MACROREGION = DataUtil.ObjectToString(dr["MACROREGION"]);
                        oGenmConsolidadoPI.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        oGenmConsolidadoPI.FECHA_INICIO = DataUtil.ObjectToString(dr["FECHA_INICIO"]);
                        oGenmConsolidadoPI.FECHA_FINAL = DataUtil.ObjectToString(dr["FECHA_FINAL"]);
                        oGenmConsolidadoPI.ID_PRIORIDAD_PI = DataUtil.ObjectToInt32(dr["ID_PRIORIDAD_PI"]);
                        oGenmConsolidadoPI.PRIORIDAD = DataUtil.ObjectToString(dr["PRIORIDAD"]);
                        oGenmConsolidadoPI.VERSION = DataUtil.ObjectToInt32(dr["VERSION"]);
                        oGenmConsolidadoPI.ID_AERODROMO = DataUtil.ObjectToInt32(dr["ID_AERODROMO"]);
                        oGenmConsolidadoPI.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        oGenmConsolidadoPI.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString());
                        lGenmConsolidadoPI.Add(oGenmConsolidadoPI);
                    }

                    cn.Close();
                    return lGenmConsolidadoPI;
                }
            }
        }

        public T_GENM_CONSOLIDADO_PI prd_obtener_proyecto_infra(int ID_CONSOLIDADO_PI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_obtener_consolidado_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Consolidado_PI", OracleDbType.Int32, ParameterDirection.Input).Value = ID_CONSOLIDADO_PI;
                    cmd.Parameters.Add("Out_Cur_Consolidado_PI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_CONSOLIDADO_PI oGenmConsolidadoPI = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        oGenmConsolidadoPI = new T_GENM_CONSOLIDADO_PI();
                        oGenmConsolidadoPI.ID_CONSOLIDADO_PI = Convert.ToInt32(dr["ID_CONSOLIDADO_PI"]);
                        oGenmConsolidadoPI.NOMBRE = DataUtil.ObjectToString(dr["NOMBRE"]);
                        oGenmConsolidadoPI.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oGenmConsolidadoPI.ESTADO = DataUtil.ObjectToString(dr["ESTADO"]);
                        oGenmConsolidadoPI.USUARIO = DataUtil.ObjectToString(dr["USUARIO"]);
                        oGenmConsolidadoPI.ID_TRABAJADOR = DataUtil.ObjectToInt32(dr["ID_TRABAJADOR"]);
                        oGenmConsolidadoPI.ID_EVALUADOR = DataUtil.ObjectToInt32(dr["ID_EVALUADOR"]);
                        oGenmConsolidadoPI.ID_DEPARTAMENTO = DataUtil.ObjectToString(dr["ID_DEPARTAMENTO"]);
                        oGenmConsolidadoPI.MACROREGION = DataUtil.ObjectToString(dr["MACROREGION"]);
                        oGenmConsolidadoPI.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        oGenmConsolidadoPI.FECHA_INICIO = DataUtil.ObjectToString(dr["FECHA_INICIO"]);
                        oGenmConsolidadoPI.FECHA_FINAL = DataUtil.ObjectToString(dr["FECHA_FINAL"]);
                        oGenmConsolidadoPI.ID_PRIORIDAD_PI = DataUtil.ObjectToInt32(dr["ID_PRIORIDAD_PI"]);
                        oGenmConsolidadoPI.OBSERVACION = DataUtil.ObjectToString(dr["OBSERVACION"]);
                        oGenmConsolidadoPI.INVERSION = DataUtil.ObjectToDecimal(dr["INVERSION"]);
                        oGenmConsolidadoPI.LECCIONES = DataUtil.ObjectToString(dr["LECCIONES"]);
                        oGenmConsolidadoPI.VERSION = DataUtil.ObjectToInt32(dr["VERSION"]);
                        oGenmConsolidadoPI.ID_USUARIO_REG = DataUtil.ObjectToInt32(dr["ID_USUARIO_REG"]);
                        oGenmConsolidadoPI.ID_AERODROMO = DataUtil.ObjectToInt32(dr["ID_AERODROMO"]);
                        oGenmConsolidadoPI.UBIGEO = DataUtil.ObjectToString(dr["UBIGEO"]);
                        oGenmConsolidadoPI.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                    }

                    cn.Close();

                    return oGenmConsolidadoPI;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_proyecto_infra(T_GENM_CONSOLIDADO_PI oGenmConsolidadoPI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_inserta_consolidado_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmConsolidadoPI.NOMBRE;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmConsolidadoPI.DESCRIPCION;
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmConsolidadoPI.ID_TRABAJADOR;
                    cmd.Parameters.Add("In_Id_Evaluador", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmConsolidadoPI.ID_EVALUADOR;
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmConsolidadoPI.ID_DEPARTAMENTO;
                    cmd.Parameters.Add("In_Macroregion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmConsolidadoPI.MACROREGION;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = oGenmConsolidadoPI.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = oGenmConsolidadoPI.FECHA_FINAL;
                    cmd.Parameters.Add("In_Id_Prioridad_PI", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmConsolidadoPI.ID_PRIORIDAD_PI;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmConsolidadoPI.OBSERVACION ?? "";
                    cmd.Parameters.Add("In_Inversion", OracleDbType.Decimal, ParameterDirection.Input).Value = oGenmConsolidadoPI.INVERSION;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmConsolidadoPI.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmConsolidadoPI.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmConsolidadoPI.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oGenmConsolidadoPI.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[15].Value.ToString())));
                    result.Add("message", cmd.Parameters[16].Value);

                    return result;
                }
            }
        }


        public Dictionary<string, object> prd_modificar_proyecto_infra(T_GENM_CONSOLIDADO_PI oGenmConsolidadoPI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_modificar_consolidado_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Consolidado_PI", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmConsolidadoPI.ID_CONSOLIDADO_PI;
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmConsolidadoPI.NOMBRE;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmConsolidadoPI.DESCRIPCION;
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmConsolidadoPI.ID_TRABAJADOR;
                    cmd.Parameters.Add("In_Id_Evaluador", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmConsolidadoPI.ID_EVALUADOR; 
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmConsolidadoPI.ID_DEPARTAMENTO;
                    cmd.Parameters.Add("In_Macroregion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmConsolidadoPI.MACROREGION;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = oGenmConsolidadoPI.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = oGenmConsolidadoPI.FECHA_FINAL;
                    cmd.Parameters.Add("In_Id_Prioridad_PI", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmConsolidadoPI.ID_PRIORIDAD_PI;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmConsolidadoPI.OBSERVACION;
                    cmd.Parameters.Add("In_Inversion", OracleDbType.Decimal, ParameterDirection.Input).Value = oGenmConsolidadoPI.INVERSION;
                    cmd.Parameters.Add("In_Lecciones", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmConsolidadoPI.LECCIONES;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmConsolidadoPI.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmConsolidadoPI.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oGenmConsolidadoPI.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmConsolidadoPI.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmConsolidadoPI.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[18].Value.ToString())));
                    result.Add("message", cmd.Parameters[19].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public List<T_GENM_ARCHIVO_PI> prd_pagina_consolidado_archivos_pi(T_GENM_ARCHIVO_PI sArchivoPI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_pagina_pro_archivos_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Consolidado_PI", OracleDbType.Varchar2, ParameterDirection.Input).Value = sArchivoPI.ID_CONSOLIDADO_PI;
                    cmd.Parameters.Add("Out_Cur_Archivo_PI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = sArchivoPI.CantRegxPag;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = sArchivoPI.Pagina;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_ARCHIVO_PI> lGenmArchivoPI = new List<T_GENM_ARCHIVO_PI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_ARCHIVO_PI oGenmArchivoPI = new T_GENM_ARCHIVO_PI();
                        oGenmArchivoPI.ID_ARCHIVO_PI = Convert.ToInt32(dr["ID_ARCHIVO_PI"]);
                        oGenmArchivoPI.NOMBRE = DataUtil.ObjectToString(dr["NOMBRE"]);
                        oGenmArchivoPI.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oGenmArchivoPI.VERSION = DataUtil.ObjectToInt32(dr["VERSION"]);
                        oGenmArchivoPI.TotalVirtual = Convert.ToInt32(cmd.Parameters[2].Value.ToString());
                        lGenmArchivoPI.Add(oGenmArchivoPI);
                    }

                    cn.Close();
                    return lGenmArchivoPI;
                }
            }
        }

        public List<T_GENM_ARCHIVO_PI> prd_pagina_actividad_archivos_pi(T_GENM_ARCHIVO_PI sArchivoPI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_pagina_act_archivos_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad_PI", OracleDbType.Varchar2, ParameterDirection.Input).Value = sArchivoPI.ID_ACTIVIDAD_PI;
                    cmd.Parameters.Add("Out_Cur_Archivo_PI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = sArchivoPI.CantRegxPag;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = sArchivoPI.Pagina;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_ARCHIVO_PI> lGenmArchivoPI = new List<T_GENM_ARCHIVO_PI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_ARCHIVO_PI oGenmArchivoPI = new T_GENM_ARCHIVO_PI();
                        oGenmArchivoPI.ID_ARCHIVO_PI = Convert.ToInt32(dr["ID_ARCHIVO_PI"]);
                        oGenmArchivoPI.NOMBRE = DataUtil.ObjectToString(dr["NOMBRE"]);
                        oGenmArchivoPI.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oGenmArchivoPI.VERSION = DataUtil.ObjectToInt32(dr["VERSION"]);
                        oGenmArchivoPI.PROGRESO = DataUtil.ObjectToInt32(dr["PROGRESO"]);
                        oGenmArchivoPI.TotalVirtual = Convert.ToInt32(cmd.Parameters[2].Value.ToString());
                        lGenmArchivoPI.Add(oGenmArchivoPI);
                    }

                    cn.Close();
                    return lGenmArchivoPI;
                }
            }
        }

        public List<T_GENM_TRABAJADOR> prd_select_trabajador()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_select_trabajador", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TRABAJADOR> lGenmTrabajador = new List<T_GENM_TRABAJADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oGenmTrabajador = new T_GENM_TRABAJADOR();
                        oGenmTrabajador.ID_TRABAJADOR = Convert.ToInt32(dr["ID_TRABAJADOR"]);
                        oGenmTrabajador.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        lGenmTrabajador.Add(oGenmTrabajador);
                    }

                    cn.Close();
                    return lGenmTrabajador;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_archivo_pi(T_GENM_ARCHIVO_PI oGenmArchivoPI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_inserta_archivo_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Consolidado_PI", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoPI.ID_CONSOLIDADO_PI;
                    cmd.Parameters.Add("In_Id_Actividad_PI", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoPI.ID_ACTIVIDAD_PI;
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoPI.NOMBRE;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoPI.DESCRIPCION;
                    cmd.Parameters.Add("In_Progreso", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivoPI.PROGRESO;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivoPI.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oGenmArchivoPI.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString())));
                    result.Add("message", cmd.Parameters[8].Value);

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_modificar_archivo_pi(T_GENM_ARCHIVO_PI oGenmArchivoPI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_modificar_archivo_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Archivo_PI", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoPI.ID_ARCHIVO_PI;
                    cmd.Parameters.Add("In_Id_Consolidado_PI", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoPI.ID_CONSOLIDADO_PI;
                    cmd.Parameters.Add("In_Id_Actividad_PI", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoPI.ID_ACTIVIDAD_PI;
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoPI.NOMBRE;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoPI.DESCRIPCION;
                    cmd.Parameters.Add("In_Progreso", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivoPI.PROGRESO;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivoPI.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmArchivoPI.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public List<T_GENM_ARCHIVO_PI> prd_pagina_archivo_versiones_pi(T_GENM_ARCHIVO_PI sArchivoPI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_pagina_archivo_vers_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Archivo_PI", OracleDbType.Varchar2, ParameterDirection.Input).Value = sArchivoPI.ID_ARCHIVO_PI;
                    cmd.Parameters.Add("Out_Cur_Archivo_PI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = sArchivoPI.CantRegxPag;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = sArchivoPI.Pagina;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_ARCHIVO_PI> lGenmArchivoPI = new List<T_GENM_ARCHIVO_PI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_ARCHIVO_PI oGenmArchivoPI = new T_GENM_ARCHIVO_PI();
                        oGenmArchivoPI.ID_ARCHIVO_PI = Convert.ToInt32(dr["ID_ARCHIVO_PI"]);
                        oGenmArchivoPI.NOMBRE = DataUtil.ObjectToString(dr["NOMBRE"]);
                        oGenmArchivoPI.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oGenmArchivoPI.VERSION = DataUtil.ObjectToInt32(dr["VERSION"]);
                        oGenmArchivoPI.FEC_ACT = DataUtil.ObjectToDateTime(dr["FEC_ACT"]);
                        oGenmArchivoPI.PROGRESO = DataUtil.ObjectToInt32(dr["PROGRESO"]);
                        oGenmArchivoPI.TotalVirtual = Convert.ToInt32(cmd.Parameters[2].Value.ToString());
                        lGenmArchivoPI.Add(oGenmArchivoPI);
                    }

                    cn.Close();
                    return lGenmArchivoPI;
                }
            }
        }

        public T_GENM_ARCHIVO_PI prd_obtener_archivo_pi(T_GENM_ARCHIVO_PI oGenmArchivoPI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_obtener_archivo_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Archivo_PI", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivoPI.ID_ARCHIVO_PI;
                    cmd.Parameters.Add("In_Version", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivoPI.VERSION;
                    cmd.Parameters.Add("Out_Cur_Consolidado_PI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_ARCHIVO_PI objGenmArchivoPI = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        objGenmArchivoPI.ID_ARCHIVO_PI = Convert.ToInt32(dr["ID_ARCHIVO_PI"]);
                        objGenmArchivoPI.NOMBRE = DataUtil.ObjectToString(dr["NOMBRE"]);
                        objGenmArchivoPI.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        objGenmArchivoPI.VERSION = DataUtil.ObjectToInt32(dr["VERSION"]);
                        objGenmArchivoPI.TotalVirtual = Convert.ToInt32(cmd.Parameters[2].Value.ToString());
                    }

                    cn.Close();

                    return objGenmArchivoPI;
                }
            }
        }

        public Dictionary<string, object> prd_eliminar_archivo_pi(T_GENM_ARCHIVO_PI oGenmArchivoPI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_eliminar_archivo_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Archivo_PI", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivoPI.ID_ARCHIVO_PI;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivoPI.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmArchivoPI.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString())));
                    result.Add("message", cmd.Parameters[4].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public List<T_GEND_PARTICIPANTE_PI> prd_select_participante_pi(int ID_CONSOLIDADO_PI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_select_participante_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Consolidado_PI", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_CONSOLIDADO_PI;
                    cmd.Parameters.Add("Out_Cur_Participante_PI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_PARTICIPANTE_PI> lGendParticipantePI = new List<T_GEND_PARTICIPANTE_PI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oGendParticipantePI = new T_GEND_PARTICIPANTE_PI();
                        oGendParticipantePI.ID_TRABAJADOR = Convert.ToInt32(dr["ID_TRABAJADOR"]);
                        oGendParticipantePI.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        lGendParticipantePI.Add(oGendParticipantePI);
                    }

                    cn.Close();
                    return lGendParticipantePI;
                }
            }
        }

        public List<T_GENM_ACTIVIDAD_PI> prd_select_actividad_pi(int ID_CONSOLIDADO_PI, int VERSION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_select_actividad_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Consolidado_PI", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_CONSOLIDADO_PI;
                    cmd.Parameters.Add("In_Version", OracleDbType.Varchar2, ParameterDirection.Input).Value = VERSION;
                    cmd.Parameters.Add("Out_Cur_Actividad_PI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Asignacion_PI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_ACTIVIDAD_PI> lGenmActividadPI = new List<T_GENM_ACTIVIDAD_PI>();
                    List<T_GENM_ACTIVIDAD_PI> actividades = new List<T_GENM_ACTIVIDAD_PI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oGenmActividadPI = new T_GENM_ACTIVIDAD_PI();
                        oGenmActividadPI.ID_ACTIVIDAD_PI = Convert.ToInt32(dr["ID_ACTIVIDAD_PI"]);
                        oGenmActividadPI.ID_CONSOLIDADO_PI = Convert.ToInt32(dr["ID_CONSOLIDADO_PI"]);
                        oGenmActividadPI.CODIGO = DataUtil.ObjectToString(dr["CODIGO"]);
                        oGenmActividadPI.NOMBRE = DataUtil.ObjectToString(dr["NOMBRE"]);
                        oGenmActividadPI.NIVEL = DataUtil.ObjectToInt32(dr["NIVEL"]);
                        oGenmActividadPI.FECHA_INICIO = DataUtil.ObjectToString(dr["FECHA_INICIO"]);
                        oGenmActividadPI.FLG_FEC_INI_HITO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_FEC_INI_HITO"]));
                        oGenmActividadPI.FECHA_FINAL = DataUtil.ObjectToString(dr["FECHA_FINAL"]);
                        oGenmActividadPI.FLG_FEC_FIN_HITO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_FEC_FIN_HITO"]));
                        oGenmActividadPI.DURACION = DataUtil.ObjectToInt32(dr["DURACION"]);
                        oGenmActividadPI.PROGRESO = DataUtil.ObjectToInt32(dr["PROGRESO"]);
                        oGenmActividadPI.DEPENDE = DataUtil.ObjectToString(dr["DEPENDE"]);
                        oGenmActividadPI.ESTADO = DataUtil.ObjectToString(dr["ESTADO"]);
                        oGenmActividadPI.RELEVANCIA = DataUtil.ObjectToInt32(dr["RELEVANCIA"]);
                        oGenmActividadPI.P_ID_ACTIVIDAD_PI = DataUtil.ObjectToInt32(dr["P_ID_ACTIVIDAD_PI"]);
                        oGenmActividadPI.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oGenmActividadPI.POSICION = DataUtil.ObjectToInt32(dr["POSICION"]);
                        oGenmActividadPI.PORCENTAJE = DataUtil.ObjectToDouble(dr["PORCENTAJE"]);

                        lGenmActividadPI.Add(oGenmActividadPI);
                    }

                    cn.Close();
                    return lGenmActividadPI;
                }
            }
        }

        public Dictionary<string, object> prd_eliminar_actividad_pi(T_GENM_ACTIVIDAD_PI oGenmActividadPI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_eliminar_actividad_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad_PI", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmActividadPI.ID_ACTIVIDAD_PI;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadPI.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmActividadPI.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString())));
                    result.Add("message", cmd.Parameters[4].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_save_version_pi(T_GENM_CONSOLIDADO_PI oGenmConsolidadoPI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_save_version_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Consolidado_PI", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmConsolidadoPI.ID_CONSOLIDADO_PI;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmConsolidadoPI.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmConsolidadoPI.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString())));
                    result.Add("message", cmd.Parameters[4].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public T_GENM_ACTIVIDAD_PI prd_obtener_actividad_pi(int ID_ACTIVIDAD_PI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_obtener_actividad_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad_PI", OracleDbType.Int32, ParameterDirection.Input).Value = ID_ACTIVIDAD_PI;
                    cmd.Parameters.Add("Out_Cur_Actividad_PI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_ACTIVIDAD_PI oGenmActividadPI = new T_GENM_ACTIVIDAD_PI();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        oGenmActividadPI.ID_ACTIVIDAD_PI = Convert.ToInt32(dr["ID_ACTIVIDAD_PI"]);
                        oGenmActividadPI.ID_CONSOLIDADO_PI = Convert.ToInt32(dr["ID_CONSOLIDADO_PI"]);
                        oGenmActividadPI.CODIGO = DataUtil.ObjectToString(dr["CODIGO"]);
                        oGenmActividadPI.NOMBRE = DataUtil.ObjectToString(dr["NOMBRE"]);
                        oGenmActividadPI.NIVEL = DataUtil.ObjectToInt32(dr["NIVEL"]);
                        oGenmActividadPI.FECHA_INICIO = DataUtil.ObjectToString(dr["FECHA_INICIO"]);
                        oGenmActividadPI.FLG_FEC_INI_HITO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_FEC_INI_HITO"]));
                        oGenmActividadPI.FECHA_FINAL = DataUtil.ObjectToString(dr["FECHA_FINAL"]);
                        oGenmActividadPI.FLG_FEC_FIN_HITO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_FEC_FIN_HITO"]));
                        oGenmActividadPI.DURACION = DataUtil.ObjectToInt32(dr["DURACION"]);
                        oGenmActividadPI.PROGRESO = DataUtil.ObjectToInt32(dr["PROGRESO"]);
                        oGenmActividadPI.PROGRESO_INI = DataUtil.ObjectToInt32(dr["PROGRESO"]);
                        oGenmActividadPI.DEPENDE = DataUtil.ObjectToInt32(dr["DEPENDE"]).ToString();
                        oGenmActividadPI.ESTADO = DataUtil.ObjectToString(dr["ESTADO"]);
                        oGenmActividadPI.RELEVANCIA = DataUtil.ObjectToInt32(dr["RELEVANCIA"]);
                        oGenmActividadPI.P_ID_ACTIVIDAD_PI = DataUtil.ObjectToInt32(dr["P_ID_ACTIVIDAD_PI"]);
                        oGenmActividadPI.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oGenmActividadPI.POSICION = DataUtil.ObjectToInt32(dr["POSICION"]);
                    }

                    cn.Close();

                    return oGenmActividadPI;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_actividad_pi(T_GENM_ACTIVIDAD_PI oGenmActividadPI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_inserta_actividad_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_P_Id_Actividad_PI", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmActividadPI.P_ID_ACTIVIDAD_PI;
                    cmd.Parameters.Add("In_Id_Consolidado_PI", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmActividadPI.ID_CONSOLIDADO_PI;
                    cmd.Parameters.Add("In_Nivel", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmActividadPI.NIVEL;
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmActividadPI.NOMBRE;
                    cmd.Parameters.Add("In_Progeso", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmActividadPI.PROGRESO;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmActividadPI.FECHA_INICIO;
                    cmd.Parameters.Add("In_Flg_Fec_Ini_Hito", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oGenmActividadPI.FLG_FEC_INI_HITO);
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmActividadPI.FECHA_FINAL;
                    cmd.Parameters.Add("In_Flg_Fec_Fin_Hito", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oGenmActividadPI.FLG_FEC_FIN_HITO); 
                    cmd.Parameters.Add("In_Depende", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadPI.DEPENDE;
                    cmd.Parameters.Add("In_Version", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadPI.VERSION;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadPI.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oGenmActividadPI.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[13].Value.ToString())));
                    result.Add("message", cmd.Parameters[14].Value);

                    return result;
                }
            }
        }


        public Dictionary<string, object> prd_modificar_actividad_pi(T_GENM_ACTIVIDAD_PI oGenmActividadPI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_modificar_actividad_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad_PI", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmActividadPI.ID_ACTIVIDAD_PI;
                    cmd.Parameters.Add("In_Nivel", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmActividadPI.NIVEL;
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmActividadPI.NOMBRE;
                    cmd.Parameters.Add("In_Progeso", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmActividadPI.PROGRESO;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmActividadPI.FECHA_INICIO;
                    cmd.Parameters.Add("In_Flg_Fec_Ini_Hito", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oGenmActividadPI.FLG_FEC_INI_HITO);
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmActividadPI.FECHA_FINAL;
                    cmd.Parameters.Add("In_Flg_Fec_Fin_Hito", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oGenmActividadPI.FLG_FEC_FIN_HITO); 
                    cmd.Parameters.Add("In_Depende", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadPI.DEPENDE; 
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadPI.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmActividadPI.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[11].Value.ToString())));
                    result.Add("message", cmd.Parameters[12].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public List<int> prd_select_versiones_pi(int ID_CONSOLIDADO_PI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_select_versiones_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Consolidado_PI", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_CONSOLIDADO_PI;
                    cmd.Parameters.Add("Out_Cur_Versiones_PI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<int> versiones = new List<int>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        versiones.Add(DataUtil.ObjectToInt32(dr["VERSION"]));
                    }

                    cn.Close();
                    return versiones;
                }
            }
        }
    }
}
