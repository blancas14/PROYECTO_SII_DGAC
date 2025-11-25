using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_PROYECTO_CHIN_DA : BaseConexion
    {
        public List<T_MAE_AERODROMO> prd_select_aerodromo(string ID_DEPARTAMENTO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_select_aerodromo", cn))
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
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_select_expl_aerodromo", cn))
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

        #region proyecto

        public List<T_GENM_PROYECTO_GANTT> prd_pagina_proyecto_gantt(T_GENM_PROYECTO_GANTT oGenmProyectoGantt)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_pagina_proyecto_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Titulo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoGantt.TITULO;
                    cmd.Parameters.Add("In_Codigo_OACI", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoGantt.CODIGO_OACI;
                    cmd.Parameters.Add("In_Id_Prioridad_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoGantt.ID_PRIORIDAD_GANTT;
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoGantt.ID_TRABAJADOR;
                    cmd.Parameters.Add("In_Ver_Todo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.BoolToString(oGenmProyectoGantt.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoGantt.ID_USUARIO_REG;
                    cmd.Parameters.Add("Out_Cur_Proyecto_Gantt", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoGantt.CantRegxPag;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoGantt.Pagina;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PROYECTO_GANTT> lGenmProyectoGantt = new List<T_GENM_PROYECTO_GANTT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var objGenmProyectoGantt = new T_GENM_PROYECTO_GANTT();
                        objGenmProyectoGantt.ID_PROYECTO_GANTT = Convert.ToInt32(dr["ID_PROYECTO_CHIN"]);
                        objGenmProyectoGantt.CODIGO_OACI = DataUtil.ObjectToString(dr["CODIGO_OACI"]);
                        objGenmProyectoGantt.TITULO = DataUtil.ObjectToString(dr["TITULO"]);
                        objGenmProyectoGantt.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        objGenmProyectoGantt.VERSION = Convert.ToInt32(dr["VERSION"]);
                        objGenmProyectoGantt.ID_PRIORIDAD_GANTT = Convert.ToInt32(dr["ID_PRIORIDAD_CHIN"]);
                        objGenmProyectoGantt.INVERSION = DataUtil.ObjectToDecimal(dr["INVERSION"]);
                        objGenmProyectoGantt.FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]);
                        objGenmProyectoGantt.FECHA_FINAL = DataUtil.ObjectToDateTime(dr["FECHA_FINAL"]);
                        objGenmProyectoGantt.USUARIO = DataUtil.ObjectToString(dr["USUARIO"]);
                        objGenmProyectoGantt.PRIORIDAD = DataUtil.ObjectToString(dr["PRIORIDAD"]);
                        objGenmProyectoGantt.PRIORIDAD_COLOR = DataUtil.ObjectToString(dr["PRIORIDAD_COLOR"]);
                        objGenmProyectoGantt.PRIORIDAD_FONDO = DataUtil.ObjectToString(dr["PRIORIDAD_FONDO"]);
                        objGenmProyectoGantt.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        objGenmProyectoGantt.TIPO = DataUtil.ObjectToString(dr["TIPO"]);
                        objGenmProyectoGantt.ID_PROYECTO_INFRA_GANTT = DataUtil.ObjectToInt32(dr["ID_PROYECTO_INFRA_CHIN"]);
                        objGenmProyectoGantt.TotalVirtual = Convert.ToInt32(cmd.Parameters[7].Value.ToString());
                        lGenmProyectoGantt.Add(objGenmProyectoGantt);
                    }

                    cn.Close();

                    return lGenmProyectoGantt;
                }
            }
        }

        public T_GENM_PROYECTO_GANTT prd_obtener_proyecto_gantt(int ID_PROYECTO_GANTT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_obtener_proyecto_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proyecto_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PROYECTO_GANTT;
                    cmd.Parameters.Add("Out_Cur_Proyecto_Gantt", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PROYECTO_GANTT oGenmProyectoGantt = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        oGenmProyectoGantt = new T_GENM_PROYECTO_GANTT();
                        oGenmProyectoGantt.ID_PROYECTO_GANTT = Convert.ToInt32(dr["ID_PROYECTO_CHIN"]);
                        oGenmProyectoGantt.CODIGO_OACI = DataUtil.ObjectToString(dr["CODIGO_OACI"]);
                        oGenmProyectoGantt.TITULO = DataUtil.ObjectToString(dr["TITULO"]);
                        oGenmProyectoGantt.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oGenmProyectoGantt.VERSION = Convert.ToInt32(dr["VERSION"]);
                        oGenmProyectoGantt.ID_PRIORIDAD_GANTT = Convert.ToInt32(dr["ID_PRIORIDAD_CHIN"]);
                        oGenmProyectoGantt.INVERSION = DataUtil.ObjectToDecimal(dr["INVERSION"]);
                        oGenmProyectoGantt.FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]);
                        oGenmProyectoGantt.FECHA_FINAL = DataUtil.ObjectToDateTime(dr["FECHA_FINAL"]);
                        oGenmProyectoGantt.USUARIO = DataUtil.ObjectToString(dr["USUARIO"]);
                        oGenmProyectoGantt.PRIORIDAD = DataUtil.ObjectToString(dr["PRIORIDAD"]);
                        oGenmProyectoGantt.PRIORIDAD_COLOR = DataUtil.ObjectToString(dr["PRIORIDAD_COLOR"]);
                        oGenmProyectoGantt.PRIORIDAD_FONDO = DataUtil.ObjectToString(dr["PRIORIDAD_FONDO"]);
                        oGenmProyectoGantt.LECCIONES = DataUtil.ObjectToString(dr["LECCIONES"]);
                        oGenmProyectoGantt.FLG_APROBADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_APROBADO"]));
                        oGenmProyectoGantt.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        oGenmProyectoGantt.ID_USUARIO_REG = Convert.ToInt32(dr["ID_USUARIO_REG"]);
                        oGenmProyectoGantt.TIPO_NOTIFICACION = DataUtil.ObjectToString(dr["TIPO_NOTIFICACION"]);
                        oGenmProyectoGantt.DIAS_NOTIFICACION = Convert.ToInt32(dr["DIAS_NOTIFICACION"]);
                        oGenmProyectoGantt.OBSERVACION = DataUtil.ObjectToString(dr["OBSERVACION"]);
                        oGenmProyectoGantt.TIPO = DataUtil.ObjectToString(dr["TIPO"]);
                        oGenmProyectoGantt.ID_PROYECTO_INFRA_GANTT = DataUtil.ObjectToInt32(dr["ID_PROYECTO_INFRA_CHIN"]);

                        oGenmProyectoGantt.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString(), VariablesWeb.AuthKey);
                        oGenmProyectoGantt.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString(), VariablesWeb.AuthKey);
                        oGenmProyectoGantt.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString(), VariablesWeb.AuthKey);

                        for (int i = 1; i <= oGenmProyectoGantt.VERSION; i++)
                        {
                            oGenmProyectoGantt.VERSIONES.Add(i);
                        }
                    }

                    cn.Close();

                    return oGenmProyectoGantt;
                }
            }
        }

        public T_GENM_PROYECTO_INFRA_GANTT prd_obtener_proyecto_infra_gantt(int ID_PROYECTO_INFRA_GANTT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_obt_proyecto_infra_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proyecto_Infra_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PROYECTO_INFRA_GANTT;
                    cmd.Parameters.Add("Out_Cur_Proyecto_Infra_Gantt", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PROYECTO_INFRA_GANTT oGenmProyectoInfraGantt = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        oGenmProyectoInfraGantt = new T_GENM_PROYECTO_INFRA_GANTT();
                        oGenmProyectoInfraGantt.ID_PROYECTO_INFRA_GANTT = Convert.ToInt32(dr["ID_PROYECTO_INFRA_CHIN"]);
                        oGenmProyectoInfraGantt.ID_PROYECTO_GANTT = Convert.ToInt32(dr["ID_PROYECTO_CHIN"]);
                        oGenmProyectoInfraGantt.ID_DEPARTAMENTO = DataUtil.ObjectToString(dr["ID_DEPARTAMENTO"]);
                        oGenmProyectoInfraGantt.ID_AERODROMO = DataUtil.ObjectToInt32(dr["ID_AERODROMO"]);
                        oGenmProyectoInfraGantt.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        oGenmProyectoInfraGantt.DEPARTAMENTO = DataUtil.ObjectToString(dr["DEPARTAMENTO"]);
                        oGenmProyectoInfraGantt.AERODROMO = DataUtil.ObjectToString(dr["AERODROMO"]);
                        oGenmProyectoInfraGantt.PERSONA_JURIDICA = DataUtil.ObjectToString(dr["PERSONA_JURIDICA"]);
                        oGenmProyectoInfraGantt.oGenmProyectoGantt.ID_USUARIO_REG = Convert.ToInt32(dr["ID_USUARIO_REG"]);
                    }

                    cn.Close();

                    return oGenmProyectoInfraGantt;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_proyecto_gantt(T_GENM_PROYECTO_GANTT oGenmProyectoGantt)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_inserta_proyecto_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Tipo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoGantt.TIPO;
                    cmd.Parameters.Add("In_Codigo_OACI", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoGantt.CODIGO_OACI;
                    cmd.Parameters.Add("In_Titulo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoGantt.TITULO;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoGantt.DESCRIPCION;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = oGenmProyectoGantt.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Final", OracleDbType.Date, ParameterDirection.Input).Value = oGenmProyectoGantt.FECHA_FINAL;
                    cmd.Parameters.Add("In_Id_Prioridad_Gantt", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoGantt.ID_PRIORIDAD_GANTT;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoGantt.OBSERVACION ?? "";
                    cmd.Parameters.Add("In_Inversion", OracleDbType.Decimal, ParameterDirection.Input).Value = oGenmProyectoGantt.INVERSION;
                    cmd.Parameters.Add("In_Tipo_Notificacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoGantt.TIPO_NOTIFICACION;
                    cmd.Parameters.Add("In_Dias_Notificacion", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoGantt.DIAS_NOTIFICACION;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoGantt.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oGenmProyectoGantt.FEC_REG;
                    cmd.Parameters.Add("In_Ubigeo", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oGenmProyectoGantt.XDISTRITO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters["Out_Flg_Result"].Value.ToString())));
                    result.Add("message", cmd.Parameters["Out_Message"].Value);

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_proyecto_infra_gantt(T_GENM_PROYECTO_INFRA_GANTT oGenmProyectoInfraGantt)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_ins_proyecto_infra_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proyecto", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoInfraGantt.ID_PROYECTO_GANTT;
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoInfraGantt.ID_DEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoInfraGantt.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoInfraGantt.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoInfraGantt.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oGenmProyectoInfraGantt.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString())));
                    result.Add("message", cmd.Parameters[7].Value);

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_modifica_proyecto_gantt(T_GENM_PROYECTO_GANTT oGenmProyectoGantt)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_modifica_proyecto_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proyecto_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoGantt.ID_PROYECTO_GANTT;
                    cmd.Parameters.Add("In_Tipo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoGantt.TIPO;
                    cmd.Parameters.Add("In_Codigo_OACI", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoGantt.CODIGO_OACI;
                    cmd.Parameters.Add("In_Titulo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoGantt.TITULO;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoGantt.DESCRIPCION;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = oGenmProyectoGantt.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Final", OracleDbType.Date, ParameterDirection.Input).Value = oGenmProyectoGantt.FECHA_FINAL;
                    cmd.Parameters.Add("In_Id_Prioridad_Gantt", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoGantt.ID_PRIORIDAD_GANTT;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoGantt.OBSERVACION ?? "";
                    cmd.Parameters.Add("In_Lecciones", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoGantt.LECCIONES ?? "";
                    cmd.Parameters.Add("In_Inversion", OracleDbType.Decimal, ParameterDirection.Input).Value = oGenmProyectoGantt.INVERSION;
                    cmd.Parameters.Add("In_Tipo_Notificacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoGantt.TIPO_NOTIFICACION;
                    cmd.Parameters.Add("In_Dias_Notificacion", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoGantt.DIAS_NOTIFICACION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oGenmProyectoGantt.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoGantt.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmProyectoGantt.FEC_ACT;
                    cmd.Parameters.Add("In_Ubigeo", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oGenmProyectoGantt.XDISTRITO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters["Out_Flg_Result"].Value.ToString())));
                    result.Add("message", cmd.Parameters["Out_Message"].Value);

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_modifica_proyecto_infra_gantt(T_GENM_PROYECTO_INFRA_GANTT oGenmProyectoInfraGantt)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_mod_proyecto_infra_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proyecto_Infra_Gantt", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoInfraGantt.ID_PROYECTO_INFRA_GANTT;
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoInfraGantt.ID_DEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoInfraGantt.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoInfraGantt.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoInfraGantt.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmProyectoInfraGantt.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString())));
                    result.Add("message", cmd.Parameters[7].Value);

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_version_gantt(T_GENM_PROYECTO_GANTT oGenmProyectoGantt)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_inserta_version_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proyecto_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoGantt.ID_PROYECTO_GANTT;
                    cmd.Parameters.Add("In_Motivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoGantt.MOTIVO;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoGantt.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmProyectoGantt.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[4].Value.ToString())));
                    result.Add("message", cmd.Parameters[5].Value);

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_check_version_gantt(T_GENM_PROYECTO_GANTT oGenmProyectoGantt)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_check_version_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proyecto_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoGantt.ID_PROYECTO_GANTT;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoGantt.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmProyectoGantt.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString())));
                    result.Add("message", cmd.Parameters[4].Value);

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_copiar_proyecto_gantt(T_GENM_PROYECTO_GANTT oGenmProyectoGantt)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_copiar_proyecto_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proyecto_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoGantt.ID_PROYECTO_GANTT;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoGantt.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oGenmProyectoGantt.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString())));
                    result.Add("message", cmd.Parameters[4].Value);

                    return result;
                }
            }
        }
        #endregion

        public List<T_MAE_PRIORIDAD_GANTT> prd_select_prioridad_gantt()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_select_prioridad_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("Out_Cur_Prioridad_Gantt", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_PRIORIDAD_GANTT> lPrioridad = new List<T_MAE_PRIORIDAD_GANTT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var objPrioridad = new T_MAE_PRIORIDAD_GANTT();
                        objPrioridad.ID_PRIORIDAD_GANTT = Convert.ToInt32(dr["ID_PRIORIDAD_CHIN"]);
                        objPrioridad.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        objPrioridad.ORDEN = DataUtil.ObjectToInt32(dr["ORDEN"]);
                        objPrioridad.COLOR = DataUtil.ObjectToString(dr["COLOR"]);
                        objPrioridad.FONDO = DataUtil.ObjectToString(dr["FONDO"]);
                        objPrioridad.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        lPrioridad.Add(objPrioridad);
                    }

                    cn.Close();

                    return lPrioridad;
                }
            }
        }

        #region prioridad

        public List<T_MAE_PRIORIDAD_GANTT> prd_pagina_prioridad_gantt(T_MAE_PRIORIDAD_GANTT objPrioridad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_pagina_prioridad_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = objPrioridad.DESCRIPCION;
                    cmd.Parameters.Add("Out_Cur_Prioridad_Gantt", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = objPrioridad.CantRegxPag;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = objPrioridad.Pagina;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_PRIORIDAD_GANTT> lPrioridad = new List<T_MAE_PRIORIDAD_GANTT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oPrioridad = new T_MAE_PRIORIDAD_GANTT();
                        oPrioridad.ID_PRIORIDAD_GANTT = Convert.ToInt32(dr["ID_PRIORIDAD_CHIN"]);
                        oPrioridad.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oPrioridad.ORDEN = DataUtil.ObjectToInt32(dr["ORDEN"]);
                        oPrioridad.COLOR = DataUtil.ObjectToString(dr["COLOR"]);
                        oPrioridad.FONDO = DataUtil.ObjectToString(dr["FONDO"]);
                        oPrioridad.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        lPrioridad.Add(oPrioridad);
                    }

                    cn.Close();

                    return lPrioridad;
                }
            }
        }

        public T_MAE_PRIORIDAD_GANTT prd_obtener_prioridad_gantt(int ID_PRIORIDAD_GANTT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_obtener_prioridad_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Prioridad_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PRIORIDAD_GANTT;
                    cmd.Parameters.Add("Out_Cur_Prioridad_Gantt", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_PRIORIDAD_GANTT objPrioridad = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        objPrioridad = new T_MAE_PRIORIDAD_GANTT();
                        objPrioridad.ID_PRIORIDAD_GANTT = Convert.ToInt32(dr["ID_PRIORIDAD_CHIN"]);
                        objPrioridad.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        objPrioridad.ORDEN = DataUtil.ObjectToInt32(dr["ORDEN"]);
                        objPrioridad.COLOR = DataUtil.ObjectToString(dr["COLOR"]);
                        objPrioridad.FONDO = DataUtil.ObjectToString(dr["FONDO"]);
                        objPrioridad.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return objPrioridad;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_prioridad_gantt(T_MAE_PRIORIDAD_GANTT objPrioridad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_inserta_prioridad_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = objPrioridad.DESCRIPCION;
                    cmd.Parameters.Add("In_Orden", OracleDbType.Int32, ParameterDirection.Input).Value = objPrioridad.ORDEN;
                    cmd.Parameters.Add("In_Color", OracleDbType.Varchar2, ParameterDirection.Input).Value = objPrioridad.COLOR;
                    cmd.Parameters.Add("In_Fondo", OracleDbType.Varchar2, ParameterDirection.Input).Value = objPrioridad.FONDO;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objPrioridad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objPrioridad.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString())));
                    result.Add("message", cmd.Parameters[7].Value);

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_modifica_prioridad_gantt(T_MAE_PRIORIDAD_GANTT objPrioridad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_modifica_prioridad_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Prioridad_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = objPrioridad.ID_PRIORIDAD_GANTT;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = objPrioridad.DESCRIPCION;
                    cmd.Parameters.Add("In_Orden", OracleDbType.Int32, ParameterDirection.Input).Value = objPrioridad.ORDEN;
                    cmd.Parameters.Add("In_Color", OracleDbType.Varchar2, ParameterDirection.Input).Value = objPrioridad.COLOR;
                    cmd.Parameters.Add("In_Fondo", OracleDbType.Varchar2, ParameterDirection.Input).Value = objPrioridad.FONDO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(objPrioridad.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objPrioridad.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objPrioridad.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString())));
                    result.Add("message", cmd.Parameters[9].Value);

                    return result;
                }
            }
        }

        #endregion

        public List<T_GENM_ACTIVIDAD_GANTT> prd_select_actividad_gantt(int ID_PROYECTO_GANTT, int VERSION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_select_actividad_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Proyecto_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PROYECTO_GANTT;
                    cmd.Parameters.Add("In_Version", OracleDbType.Int32, ParameterDirection.Input).Value = VERSION;
                    cmd.Parameters.Add("Out_Cur_Actividad_Gantt", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Recurso_Gantt", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_ACTIVIDAD_GANTT> lGenmActividadGantt = new List<T_GENM_ACTIVIDAD_GANTT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oGenmActividadGantt = new T_GENM_ACTIVIDAD_GANTT();
                        oGenmActividadGantt.ID_ACTIVIDAD_GANTT = Convert.ToInt32(dr["ID_ACTIVIDAD_CHIN"]);
                        oGenmActividadGantt.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oGenmActividadGantt.FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]);
                        oGenmActividadGantt.FECHA_FINAL = DataUtil.ObjectToDateTime(dr["FECHA_FINAL"]);
                        oGenmActividadGantt.DURACION = DataUtil.ObjectToInt32(dr["DURACION"]);
                        oGenmActividadGantt.PROGRESO = DataUtil.ObjectToDecimal(dr["PROGRESO"]);
                        oGenmActividadGantt.PROGRESOPROG = DataUtil.ObjectToDecimal(dr["AVANCE_PROGRAMADO"]);
                        oGenmActividadGantt.ORDENADOR = DataUtil.ObjectToInt32(dr["ORDENADOR"]);
                        oGenmActividadGantt.TIPO = DataUtil.ObjectToString(dr["TIPO"]);
                        oGenmActividadGantt.VERSION = DataUtil.ObjectToInt32(dr["VERSION"]);
                        oGenmActividadGantt.P_ID_ACTIVIDAD_GANTT = DataUtil.ObjectToInt32(dr["P_ID_ACTIVIDAD_CHIN"]);
                        oGenmActividadGantt.ID_RECURSO_GANTT = DataUtil.ObjectToInt32(dr["ID_RECURSO_CHIN"]);

                        oGenmActividadGantt.MONTO_ASIGNADO = DataUtil.ObjectToDecimal(dr["MONTO_ASIGNADO"]);
                        oGenmActividadGantt.MONTO_PROGRAMADO = DataUtil.ObjectToDecimal(dr["MONTO_PROGRAMADO"]);
                        oGenmActividadGantt.MONTO_PAGADO = DataUtil.ObjectToDecimal(dr["MONTO_PAGADO"]);
                        oGenmActividadGantt.MONTO_REAL_AVAN = DataUtil.ObjectToDecimal(dr["MONTO_REAL_AVANZADO"]);

                        foreach (DataRow dr1 in ds.Tables[1].Rows)
                        {
                            if (oGenmActividadGantt.ID_ACTIVIDAD_GANTT == Convert.ToInt32(dr1["ID_ACTIVIDAD_CHIN"]))
                                oGenmActividadGantt.STR_RECURSO_GANTT = oGenmActividadGantt.STR_RECURSO_GANTT + Convert.ToInt32(dr1["ID_RECURSO_CHIN"]).ToString() + ",";
                        }
                        oGenmActividadGantt.STR_RECURSO_GANTT = DataUtil.NullString(oGenmActividadGantt.STR_RECURSO_GANTT).Length > 0 ? oGenmActividadGantt.STR_RECURSO_GANTT.Substring(0, oGenmActividadGantt.STR_RECURSO_GANTT.Length - 1) : "";

                        lGenmActividadGantt.Add(oGenmActividadGantt);
                    }

                    cn.Close();

                    return lGenmActividadGantt;
                }
            }
        }

        #region Update gantt tasks

        public Dictionary<string, object> prd_inserta_actividad_gantt(T_GENM_ACTIVIDAD_GANTT oGenmActividadGantt, XElement xEleRecurso)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_inserta_actividad_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proyecto_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadGantt.ID_PROYECTO_GANTT;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmActividadGantt.DESCRIPCION;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = oGenmActividadGantt.FECHA_INICIO;
                    cmd.Parameters.Add("In_Duracion", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadGantt.DURACION;
                    cmd.Parameters.Add("In_Progeso", OracleDbType.Decimal, ParameterDirection.Input).Value = oGenmActividadGantt.PROGRESO;

                    cmd.Parameters.Add("In_ProgesoProg", OracleDbType.Decimal, ParameterDirection.Input).Value = oGenmActividadGantt.PROGRESOPROG;

                    cmd.Parameters.Add("In_Tipo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmActividadGantt.TIPO;
                    cmd.Parameters.Add("In_P_Id_Actividad_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadGantt.P_ID_ACTIVIDAD_GANTT;
                    //cmd.Parameters.Add("In_Id_Recurso_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadGantt.ID_RECURSO_GANTT;
                    cmd.Parameters.Add("In_Id_Recurso_Gantt", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleRecurso.ToString();

                    cmd.Parameters.Add("In_Masignado", OracleDbType.Decimal, ParameterDirection.Input).Value = oGenmActividadGantt.MONTO_ASIGNADO;
                    cmd.Parameters.Add("In_Mprogramado", OracleDbType.Decimal, ParameterDirection.Input).Value = oGenmActividadGantt.MONTO_PROGRAMADO;
                    cmd.Parameters.Add("In_Mpagado", OracleDbType.Decimal, ParameterDirection.Input).Value = oGenmActividadGantt.MONTO_PAGADO;
                    cmd.Parameters.Add("In_Mreal", OracleDbType.Decimal, ParameterDirection.Input).Value = oGenmActividadGantt.MONTO_REAL_AVAN;


                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadGantt.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oGenmActividadGantt.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters["Out_Flg_Result"].Value.ToString())));
                    result.Add("message", cmd.Parameters["Out_Message"].Value);

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_modifica_actividad_gantt(T_GENM_ACTIVIDAD_GANTT oGenmActividadGantt, XElement xEleRecurso)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_modifica_actividad_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadGantt.ID_ACTIVIDAD_GANTT;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmActividadGantt.DESCRIPCION;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = oGenmActividadGantt.FECHA_INICIO;
                    cmd.Parameters.Add("In_Duracion", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadGantt.DURACION;
                    cmd.Parameters.Add("In_Progeso", OracleDbType.Decimal, ParameterDirection.Input).Value = oGenmActividadGantt.PROGRESO;

                    cmd.Parameters.Add("In_ProgesoProg", OracleDbType.Decimal, ParameterDirection.Input).Value = oGenmActividadGantt.PROGRESOPROG;

                    cmd.Parameters.Add("In_Tipo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmActividadGantt.TIPO;
                    cmd.Parameters.Add("In_P_Id_Actividad_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadGantt.P_ID_ACTIVIDAD_GANTT;
                    //cmd.Parameters.Add("In_Id_Recurso_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadGantt.ID_RECURSO_GANTT;
                    cmd.Parameters.Add("In_Id_Recurso_Gantt", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleRecurso.ToString();

                    cmd.Parameters.Add("In_Masignado", OracleDbType.Decimal, ParameterDirection.Input).Value = oGenmActividadGantt.MONTO_ASIGNADO;
                    cmd.Parameters.Add("In_Mprogramado", OracleDbType.Decimal, ParameterDirection.Input).Value = oGenmActividadGantt.MONTO_PROGRAMADO;
                    cmd.Parameters.Add("In_Mpagado", OracleDbType.Decimal, ParameterDirection.Input).Value = oGenmActividadGantt.MONTO_PAGADO;
                    cmd.Parameters.Add("In_Mreal", OracleDbType.Decimal, ParameterDirection.Input).Value = oGenmActividadGantt.MONTO_REAL_AVAN;


                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadGantt.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmActividadGantt.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters["Out_Flg_Result"].Value.ToString())));
                    result.Add("message", cmd.Parameters["Out_Message"].Value);

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_elimina_actividad_gantt(T_GENM_ACTIVIDAD_GANTT oGenmActividadGantt)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_elimina_actividad_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadGantt.ID_ACTIVIDAD_GANTT;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadGantt.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmActividadGantt.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString())));
                    result.Add("message", cmd.Parameters[4].Value);

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_ordena_actividad_gantt(T_GENM_ACTIVIDAD_GANTT oGenmActividadGantt)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_ordena_actividad_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadGantt.ID_ACTIVIDAD_GANTT;
                    cmd.Parameters.Add("In_Destino", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmActividadGantt.DESTINO;
                    cmd.Parameters.Add("In_Ordenador", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadGantt.ORDENADOR;
                    cmd.Parameters.Add("In_P_Id_Actividad_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadGantt.P_ID_ACTIVIDAD_GANTT;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadGantt.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmActividadGantt.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString())));
                    result.Add("message", cmd.Parameters[7].Value);

                    return result;
                }
            }
        }

        #endregion

        public List<T_GENM_ENLACE_GANTT> prd_select_enlace_gantt(int ID_PROYECTO_GANTT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_select_enlace_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Proyecto_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PROYECTO_GANTT;
                    cmd.Parameters.Add("Out_Cur_Enlace_Gantt", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_ENLACE_GANTT> lGenmEnlaceGantt = new List<T_GENM_ENLACE_GANTT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oGenmEnlaceGantt = new T_GENM_ENLACE_GANTT();
                        oGenmEnlaceGantt.ID_ENLACE_GANTT = Convert.ToInt32(dr["ID_ENLACE_CHIN"]);
                        oGenmEnlaceGantt.TIPO = DataUtil.ObjectToString(dr["TIPO"]);
                        oGenmEnlaceGantt.ID_ACTIVIDAD_ORIGEN_GANTT = DataUtil.ObjectToInt32(dr["ID_ACTIVIDAD_ORIGEN_CHIN"]);
                        oGenmEnlaceGantt.ID_ACTIVIDAD_DESTINO_GANTT = DataUtil.ObjectToInt32(dr["ID_ACTIVIDAD_DESTINO_CHIN"]);
                        lGenmEnlaceGantt.Add(oGenmEnlaceGantt);
                    }

                    cn.Close();

                    return lGenmEnlaceGantt;
                }
            }
        }

        #region Update gantt links

        public Dictionary<string, object> prd_inserta_enlace_gantt(T_GENM_ENLACE_GANTT oGenmEnlaceGantt)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_inserta_enlace_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proyecto_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmEnlaceGantt.ID_PROYECTO_GANTT;
                    cmd.Parameters.Add("In_Tipo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmEnlaceGantt.TIPO;
                    cmd.Parameters.Add("In_Id_Actividad_Origen_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmEnlaceGantt.ID_ACTIVIDAD_ORIGEN_GANTT;
                    cmd.Parameters.Add("In_Id_Actividad_Destino_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmEnlaceGantt.ID_ACTIVIDAD_DESTINO_GANTT;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmEnlaceGantt.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oGenmEnlaceGantt.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString())));
                    result.Add("message", cmd.Parameters[7].Value);

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_modifica_enlace_gantt(T_GENM_ENLACE_GANTT oGenmEnlaceGantt)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_modifica_enlace_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Enlace_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmEnlaceGantt.ID_ENLACE_GANTT;
                    cmd.Parameters.Add("In_Tipo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmEnlaceGantt.TIPO;
                    cmd.Parameters.Add("In_Id_Actividad_Origen_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmEnlaceGantt.ID_ACTIVIDAD_ORIGEN_GANTT;
                    cmd.Parameters.Add("In_Id_Actividad_Destino_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmEnlaceGantt.ID_ACTIVIDAD_DESTINO_GANTT;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmEnlaceGantt.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmEnlaceGantt.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[10].Value.ToString())));
                    result.Add("message", cmd.Parameters[11].Value);

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_elimina_enlace_gantt(T_GENM_ENLACE_GANTT oGenmEnlaceGantt)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_elimina_enlace_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Enlace_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmEnlaceGantt.ID_ENLACE_GANTT;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmEnlaceGantt.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmEnlaceGantt.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString())));
                    result.Add("message", cmd.Parameters[4].Value);

                    return result;
                }
            }
        }

        #endregion

        public List<T_GENM_ARCHIVO_GANTT> prd_pagina_archivo_gantt(T_GENM_ARCHIVO_GANTT oGenmArchivoGantt)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_pagina_archivo_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Elemento_Gantt", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoGantt.ID_ELEMENTO_GANTT;
                    cmd.Parameters.Add("In_Tipo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoGantt.TIPO;
                    cmd.Parameters.Add("Out_Cur_Archivo_Gantt", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivoGantt.CantRegxPag;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivoGantt.Pagina;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_ARCHIVO_GANTT> lGenmArchivoGantt = new List<T_GENM_ARCHIVO_GANTT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_ARCHIVO_GANTT objGenmArchivoGantt = new T_GENM_ARCHIVO_GANTT();
                        objGenmArchivoGantt.ID_ARCHIVO_GANTT = Convert.ToInt32(dr["ID_ARCHIVO_CHIN"]);
                        objGenmArchivoGantt.ID_ELEMENTO_GANTT = Convert.ToInt32(dr["ID_ELEMENTO_CHIN"]);
                        objGenmArchivoGantt.IDENTIFICADOR = DataUtil.ObjectToString(dr["IDENTIFICADOR"]);
                        objGenmArchivoGantt.NOMBRE = DataUtil.ObjectToString(dr["NOMBRE"]);
                        objGenmArchivoGantt.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        objGenmArchivoGantt.TIPO = DataUtil.ObjectToString(dr["TIPO"]);
                        objGenmArchivoGantt.FECHA_ARCHIVO = DataUtil.DateToStrDMY(dr["FEC_REG"]);
                        objGenmArchivoGantt.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString());
                        lGenmArchivoGantt.Add(objGenmArchivoGantt);
                    }

                    cn.Close();
                    return lGenmArchivoGantt;
                }
            }
        }

        #region files

        public Dictionary<string, object> prd_inserta_archivo_gantt(T_GENM_ARCHIVO_GANTT oGenmArchivoGantt)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_inserta_archivo_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Elemento_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivoGantt.ID_ELEMENTO_GANTT;
                    cmd.Parameters.Add("In_Identificador", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoGantt.IDENTIFICADOR;
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoGantt.NOMBRE;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoGantt.DESCRIPCION;
                    cmd.Parameters.Add("In_Tipo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoGantt.TIPO;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivoGantt.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oGenmArchivoGantt.FEC_REG;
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

        public Dictionary<string, object> prd_elimina_archivo_gantt(T_GENM_ARCHIVO_GANTT oGenmArchivoGantt)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_elimina_archivo_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Archivo_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivoGantt.ID_ARCHIVO_GANTT;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivoGantt.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmArchivoGantt.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString())));
                    result.Add("message", cmd.Parameters[4].Value);

                    return result;
                }
            }
        }

        #endregion

        public List<T_GENM_RECURSO_GANTT> prd_select_recurso_gantt(int ID_PROYECTO_GANTT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_select_recurso_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Proyecto_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PROYECTO_GANTT;
                    cmd.Parameters.Add("Out_Cur_Recurso_Gantt", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RECURSO_GANTT> lGenmRecursoGantt = new List<T_GENM_RECURSO_GANTT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oGenmRecursoGantt = new T_GENM_RECURSO_GANTT();
                        oGenmRecursoGantt.ID_RECURSO_GANTT = Convert.ToInt32(dr["ID_RECURSO_CHIN"]);
                        oGenmRecursoGantt.ID_PROYECTO_GANTT = Convert.ToInt32(dr["ID_PROYECTO_CHIN"]);
                        oGenmRecursoGantt.ID_TRABAJADOR = Convert.ToInt32(dr["ID_TRABAJADOR"]);
                        oGenmRecursoGantt.LOGIN = Convert.ToString(dr["LOGIN"]);
                        oGenmRecursoGantt.TRABAJADOR = Convert.ToString(dr["TRABAJADOR"]);
                        oGenmRecursoGantt.TIPO = DataUtil.ObjectToString(dr["TIPO"]);
                        oGenmRecursoGantt.FEC_REG = DataUtil.ObjectToDateTime(dr["FEC_REG"]);
                        oGenmRecursoGantt.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        lGenmRecursoGantt.Add(oGenmRecursoGantt);
                    }

                    cn.Close();

                    return lGenmRecursoGantt;
                }
            }
        }

        #region recursos

        public List<T_GENM_RECURSO_GANTT> prd_pagina_recurso_gantt(T_GENM_RECURSO_GANTT oGenmRecursoGantt)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_pagina_recurso_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Proyecto_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmRecursoGantt.ID_PROYECTO_GANTT;
                    cmd.Parameters.Add("Out_Cur_Recurso_Gantt", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmRecursoGantt.CantRegxPag;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmRecursoGantt.Pagina;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RECURSO_GANTT> lGenmRecursoGantt = new List<T_GENM_RECURSO_GANTT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var objGenmRecursoGantt = new T_GENM_RECURSO_GANTT();
                        objGenmRecursoGantt.ID_RECURSO_GANTT = Convert.ToInt32(dr["ID_RECURSO_CHIN"]);
                        objGenmRecursoGantt.ID_PROYECTO_GANTT = Convert.ToInt32(dr["ID_PROYECTO_CHIN"]);
                        objGenmRecursoGantt.ID_TRABAJADOR = Convert.ToInt32(dr["ID_TRABAJADOR"]);
                        objGenmRecursoGantt.TRABAJADOR = DataUtil.ObjectToString(dr["TRABAJADOR"]);
                        objGenmRecursoGantt.TIPO = DataUtil.ObjectToString(dr["TIPO"]);
                        objGenmRecursoGantt.FEC_REG = DataUtil.ObjectToDateTime(dr["FEC_REG"]);
                        objGenmRecursoGantt.FEC_ACT = DataUtil.ObjectToDateTime(dr["FEC_ACT"]);
                        objGenmRecursoGantt.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        objGenmRecursoGantt.TotalVirtual = Convert.ToInt32(cmd.Parameters[2].Value.ToString());
                        lGenmRecursoGantt.Add(objGenmRecursoGantt);
                    }

                    cn.Close();

                    return lGenmRecursoGantt;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_recurso_gantt(T_GENM_RECURSO_GANTT oGenmRecursoGantt)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_inserta_recurso_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proyecto_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmRecursoGantt.ID_PROYECTO_GANTT;
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmRecursoGantt.ID_TRABAJADOR;
                    cmd.Parameters.Add("In_Tipo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmRecursoGantt.TIPO;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmRecursoGantt.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oGenmRecursoGantt.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[5].Value.ToString())));
                    result.Add("message", cmd.Parameters[6].Value);

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_elimina_recurso_gantt(T_GENM_RECURSO_GANTT oGenmRecursoGantt)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_elimina_recurso_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Recurso_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmRecursoGantt.ID_RECURSO_GANTT;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmRecursoGantt.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmRecursoGantt.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString())));
                    result.Add("message", cmd.Parameters[4].Value);

                    return result;
                }
            }
        }

        #endregion

        #region Lecciones Aprendidas

        public List<T_GENM_LECCION_GANTT> prd_select_leccion_gantt(int ID_PROYECTO_GANTT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_select_leccion_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Proyecto_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PROYECTO_GANTT;
                    cmd.Parameters.Add("Out_Cur_Leccion_Gantt", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_LECCION_GANTT> lGenmLeccionGantt = new List<T_GENM_LECCION_GANTT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oGenmLeccionGantt = new T_GENM_LECCION_GANTT();
                        oGenmLeccionGantt.ID_LECCION_GANTT = Convert.ToInt32(dr["ID_LECCION_CHIN"]);
                        oGenmLeccionGantt.ID_PROYECTO_GANTT = Convert.ToInt32(dr["ID_PROYECTO_CHIN"]);
                        oGenmLeccionGantt.ID_RECURSO_GANTT = Convert.ToInt32(dr["ID_RECURSO_CHIN"]);
                        oGenmLeccionGantt.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oGenmLeccionGantt.FEC_REG = DataUtil.ObjectToDateTime(dr["FEC_REG"]);
                        oGenmLeccionGantt.FEC_ACT = DataUtil.ObjectToDateTime(dr["FEC_ACT"]);
                        oGenmLeccionGantt.ID_TRABAJADOR = Convert.ToInt32(dr["ID_TRABAJADOR"]);
                        oGenmLeccionGantt.TRABAJADOR = DataUtil.ObjectToString(dr["TRABAJADOR"]);
                        oGenmLeccionGantt.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        lGenmLeccionGantt.Add(oGenmLeccionGantt);
                    }

                    cn.Close();

                    return lGenmLeccionGantt;
                }
            }
        }

        public T_GENM_LECCION_GANTT prd_obtener_leccion_gantt(int ID_LECCION_GANTT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_obtener_leccion_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Leccion_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = ID_LECCION_GANTT;
                    cmd.Parameters.Add("Out_Cur_Leccion_Gantt", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_LECCION_GANTT oGenmLeccionGantt = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        oGenmLeccionGantt = new T_GENM_LECCION_GANTT();
                        oGenmLeccionGantt.ID_LECCION_GANTT = Convert.ToInt32(dr["ID_LECCION_CHIN"]);
                        oGenmLeccionGantt.ID_PROYECTO_GANTT = Convert.ToInt32(dr["ID_PROYECTO_CHIN"]);
                        oGenmLeccionGantt.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oGenmLeccionGantt.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return oGenmLeccionGantt;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_leccion_gantt(T_GENM_LECCION_GANTT oGenmLeccionGantt)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_inserta_leccion_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proyecto_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmLeccionGantt.ID_PROYECTO_GANTT;
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmLeccionGantt.ID_TRABAJADOR;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmLeccionGantt.DESCRIPCION;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmLeccionGantt.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oGenmLeccionGantt.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[5].Value.ToString())));
                    result.Add("message", cmd.Parameters[6].Value);

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_modifica_leccion_gantt(T_GENM_LECCION_GANTT oGenmLeccionGantt)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_modifica_leccion_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Leccion_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmLeccionGantt.ID_LECCION_GANTT;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmLeccionGantt.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oGenmLeccionGantt.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmLeccionGantt.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmLeccionGantt.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[5].Value.ToString())));
                    result.Add("message", cmd.Parameters[6].Value);

                    return result;
                }
            }
        }
        #endregion

        #region Aerodromo

        public List<T_MAE_AERODROMO> PRD_SELECT_OACI_BY_DEP(string XDEPARTAMENTO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.PRD_SELECT_OACI_BY_DEP", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XDEPARTAMENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Oaci", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_AERODROMO> l_MAE_AERODROMO = new List<T_MAE_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oAerodromo = new T_MAE_AERODROMO();
                        oAerodromo.OACI = DataUtil.NullString(dr["OACI"]);
                        oAerodromo.DESCRIPCION = DataUtil.NullString(dr["OACI"]) + " - " + DataUtil.NullString(dr["DESCRIPCION"]);

                        l_MAE_AERODROMO.Add(oAerodromo);
                    }

                    cn.Close();

                    return l_MAE_AERODROMO;
                }
            }
        }

        #endregion


        #region AYUDA MEMORIA

        public List<T_GENM_ARCHIVO_GANTT> prd_pagina_file_gantt(T_GENM_ARCHIVO_GANTT oGenmArchivoGantt)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_pagina_file_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Elemento_Gantt", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoGantt.ID_ELEMENTO_GANTT;
                    cmd.Parameters.Add("In_Tipo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoGantt.TIPO;
                    cmd.Parameters.Add("Out_Cur_Archivo_Gantt", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivoGantt.CantRegxPag;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivoGantt.Pagina;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_ARCHIVO_GANTT> lGenmArchivoGantt = new List<T_GENM_ARCHIVO_GANTT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_ARCHIVO_GANTT objGenmArchivoGantt = new T_GENM_ARCHIVO_GANTT();
                        objGenmArchivoGantt.ID_ARCHIVO_GANTT = Convert.ToInt32(dr["ID_ARCHIVO_CHIN"]);
                        objGenmArchivoGantt.ID_ELEMENTO_GANTT = Convert.ToInt32(dr["ID_ELEMENTO_CHIN"]);
                        objGenmArchivoGantt.IDENTIFICADOR = DataUtil.ObjectToString(dr["IDENTIFICADOR"]);
                        objGenmArchivoGantt.NOMBRE = DataUtil.ObjectToString(dr["NOMBRE"]);
                        objGenmArchivoGantt.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        objGenmArchivoGantt.TIPO = DataUtil.ObjectToString(dr["TIPO"]);
                        objGenmArchivoGantt.FECHA_ARCHIVO = DataUtil.ObjectToDateTime(dr["FEC_REG"]).ToString("dd/MM/yyyy hh:mm:ss tt");
                        objGenmArchivoGantt.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString());
                        lGenmArchivoGantt.Add(objGenmArchivoGantt);
                    }

                    cn.Close();
                    return lGenmArchivoGantt;
                }
            }
        }

        public Dictionary<string, object> prd_elimina_file_gantt(T_GENM_ARCHIVO_GANTT oGenmArchivoGantt)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_elimina_file_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Archivo_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivoGantt.ID_ARCHIVO_GANTT;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivoGantt.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmArchivoGantt.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString())));
                    result.Add("message", cmd.Parameters[4].Value);

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_file_gantt(T_GENM_ARCHIVO_GANTT oGenmArchivoGantt)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.prd_inserta_file_gantt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Elemento_Gantt", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivoGantt.ID_ELEMENTO_GANTT;
                    cmd.Parameters.Add("In_Identificador", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoGantt.IDENTIFICADOR;
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoGantt.NOMBRE;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoGantt.DESCRIPCION;
                    cmd.Parameters.Add("In_Tipo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoGantt.TIPO;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivoGantt.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oGenmArchivoGantt.FEC_REG;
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

        #endregion

        #region REMOVE PROYECTO
        public Dictionary<string, object> prd_Remove_Proyecto(T_GENM_PROYECTO_GANTT oGenm)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CHIN.PRD_REMOVE_PROYECT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proyecto", OracleDbType.Int32, ParameterDirection.Input).Value = oGenm.ID_PROYECTO_GANTT;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenm.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenm.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters["Out_Flg_Result"].Value.ToString())));
                    result.Add("message", cmd.Parameters["Out_Message"].Value);

                    return result;
                }
            }
        }
        #endregion
    }
}
