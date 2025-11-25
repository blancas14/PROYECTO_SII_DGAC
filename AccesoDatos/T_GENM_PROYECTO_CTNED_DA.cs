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
    public class T_GENM_PROYECTO_CTNED_DA : BaseConexion
    {
        public List<T_MAE_AERODROMO> prd_select_aerodromo(string ID_DEPARTAMENTO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_select_aerodromo", cn))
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
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_select_expl_aerodromo", cn))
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

        public List<T_GENM_PROYECTO_CTNED> prd_pagina_proyecto_ctned(T_GENM_PROYECTO_CTNED oGenmProyectoCtned)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_pagina_proyecto_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Titulo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoCtned.TITULO;
                    cmd.Parameters.Add("In_Id_Prioridad_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoCtned.ID_PRIORIDAD_CTNED;
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoCtned.ID_TRABAJADOR;
                    cmd.Parameters.Add("In_Ver_Todo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.BoolToString(oGenmProyectoCtned.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoCtned.ID_USUARIO_REG; 
                    cmd.Parameters.Add("Out_Cur_Proyecto_Ctned", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoCtned.CantRegxPag;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoCtned.Pagina;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PROYECTO_CTNED> lGenmProyectoCtned = new List<T_GENM_PROYECTO_CTNED>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var objGenmProyectoCtned = new T_GENM_PROYECTO_CTNED();
                        objGenmProyectoCtned.ID_PROYECTO_CTNED = Convert.ToInt32(dr["ID_PROYECTO_CTNED"]);
                        objGenmProyectoCtned.TITULO = DataUtil.ObjectToString(dr["TITULO"]);
                        objGenmProyectoCtned.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        objGenmProyectoCtned.VERSION = Convert.ToInt32(dr["VERSION"]);
                        objGenmProyectoCtned.ID_PRIORIDAD_CTNED = Convert.ToInt32(dr["ID_PRIORIDAD_CTNED"]);
                        objGenmProyectoCtned.INVERSION = DataUtil.ObjectToDecimal(dr["INVERSION"]);
                        objGenmProyectoCtned.FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]);
                        objGenmProyectoCtned.FECHA_FINAL = DataUtil.ObjectToDateTime(dr["FECHA_FINAL"]);
                        objGenmProyectoCtned.USUARIO = DataUtil.ObjectToString(dr["USUARIO"]);
                        objGenmProyectoCtned.PRIORIDAD = DataUtil.ObjectToString(dr["PRIORIDAD"]);
                        objGenmProyectoCtned.PRIORIDAD_COLOR = DataUtil.ObjectToString(dr["PRIORIDAD_COLOR"]);
                        objGenmProyectoCtned.PRIORIDAD_FONDO = DataUtil.ObjectToString(dr["PRIORIDAD_FONDO"]);
                        objGenmProyectoCtned.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        objGenmProyectoCtned.TIPO = DataUtil.ObjectToString(dr["TIPO"]);
                        objGenmProyectoCtned.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString());
                        lGenmProyectoCtned.Add(objGenmProyectoCtned);
                    }

                    cn.Close();

                    return lGenmProyectoCtned;
                }
            }
        }

        public T_GENM_PROYECTO_CTNED prd_obtener_proyecto_ctned(int ID_PROYECTO_CTNED)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_obtener_proyecto_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proyecto_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PROYECTO_CTNED;
                    cmd.Parameters.Add("Out_Cur_Proyecto_Ctned", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PROYECTO_CTNED oGenmProyectoCtned = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        oGenmProyectoCtned = new T_GENM_PROYECTO_CTNED();
                        oGenmProyectoCtned.ID_PROYECTO_CTNED = Convert.ToInt32(dr["ID_PROYECTO_CTNED"]);
                        oGenmProyectoCtned.TITULO = DataUtil.ObjectToString(dr["TITULO"]);
                        oGenmProyectoCtned.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oGenmProyectoCtned.VERSION = Convert.ToInt32(dr["VERSION"]);
                        oGenmProyectoCtned.ID_PRIORIDAD_CTNED = Convert.ToInt32(dr["ID_PRIORIDAD_CTNED"]);
                        oGenmProyectoCtned.INVERSION = DataUtil.ObjectToDecimal(dr["INVERSION"]);
                        oGenmProyectoCtned.FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]);
                        oGenmProyectoCtned.FECHA_FINAL = DataUtil.ObjectToDateTime(dr["FECHA_FINAL"]);
                        oGenmProyectoCtned.USUARIO = DataUtil.ObjectToString(dr["USUARIO"]);
                        oGenmProyectoCtned.PRIORIDAD = DataUtil.ObjectToString(dr["PRIORIDAD"]);
                        oGenmProyectoCtned.PRIORIDAD_COLOR = DataUtil.ObjectToString(dr["PRIORIDAD_COLOR"]);
                        oGenmProyectoCtned.PRIORIDAD_FONDO = DataUtil.ObjectToString(dr["PRIORIDAD_FONDO"]);
                        oGenmProyectoCtned.LECCIONES = DataUtil.ObjectToString(dr["LECCIONES"]);
                        oGenmProyectoCtned.FLG_APROBADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_APROBADO"]));
                        oGenmProyectoCtned.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        oGenmProyectoCtned.ID_USUARIO_REG = Convert.ToInt32(dr["ID_USUARIO_REG"]);
                        oGenmProyectoCtned.TIPO_NOTIFICACION = DataUtil.ObjectToString(dr["TIPO_NOTIFICACION"]);
                        oGenmProyectoCtned.DIAS_NOTIFICACION = Convert.ToInt32(dr["DIAS_NOTIFICACION"]);
                        oGenmProyectoCtned.OBSERVACION = DataUtil.ObjectToString(dr["OBSERVACION"]);
                        oGenmProyectoCtned.TIPO = DataUtil.ObjectToString(dr["TIPO"]);

                        for (int i = 1; i <= oGenmProyectoCtned.VERSION; i++)
                        {
                            oGenmProyectoCtned.VERSIONES.Add(i);
                        }
                    }

                    cn.Close();

                    return oGenmProyectoCtned;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_proyecto_ctned(T_GENM_PROYECTO_CTNED oGenmProyectoCtned)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_inserta_proyecto_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Tipo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoCtned.TIPO;
                    cmd.Parameters.Add("In_Titulo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoCtned.TITULO;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoCtned.DESCRIPCION;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = oGenmProyectoCtned.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Final", OracleDbType.Date, ParameterDirection.Input).Value = oGenmProyectoCtned.FECHA_FINAL;
                    cmd.Parameters.Add("In_Id_Prioridad_Ctned", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoCtned.ID_PRIORIDAD_CTNED;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoCtned.OBSERVACION ?? "";
                    cmd.Parameters.Add("In_Inversion", OracleDbType.Decimal, ParameterDirection.Input).Value = oGenmProyectoCtned.INVERSION;
                    cmd.Parameters.Add("In_Tipo_Notificacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoCtned.TIPO_NOTIFICACION;
                    cmd.Parameters.Add("In_Dias_Notificacion", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoCtned.DIAS_NOTIFICACION;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoCtned.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oGenmProyectoCtned.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[12].Value.ToString())));
                    result.Add("message", cmd.Parameters[13].Value);

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_modifica_proyecto_ctned(T_GENM_PROYECTO_CTNED oGenmProyectoCtned)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_modifica_proyecto_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proyecto_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoCtned.ID_PROYECTO_CTNED;
                    cmd.Parameters.Add("In_Tipo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoCtned.TIPO;
                    cmd.Parameters.Add("In_Titulo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoCtned.TITULO;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoCtned.DESCRIPCION;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = oGenmProyectoCtned.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Final", OracleDbType.Date, ParameterDirection.Input).Value = oGenmProyectoCtned.FECHA_FINAL;
                    cmd.Parameters.Add("In_Id_Prioridad_Ctned", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoCtned.ID_PRIORIDAD_CTNED;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoCtned.OBSERVACION ?? "";
                    cmd.Parameters.Add("In_Lecciones", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoCtned.LECCIONES ?? "";
                    cmd.Parameters.Add("In_Inversion", OracleDbType.Decimal, ParameterDirection.Input).Value = oGenmProyectoCtned.INVERSION;
                    cmd.Parameters.Add("In_Tipo_Notificacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoCtned.TIPO_NOTIFICACION;
                    cmd.Parameters.Add("In_Dias_Notificacion", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoCtned.DIAS_NOTIFICACION; 
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oGenmProyectoCtned.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoCtned.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmProyectoCtned.FEC_ACT;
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

        public Dictionary<string, object> prd_inserta_version_ctned(T_GENM_PROYECTO_CTNED oGenmProyectoCtned)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_inserta_version_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proyecto_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoCtned.ID_PROYECTO_CTNED;
                    cmd.Parameters.Add("In_Motivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmProyectoCtned.MOTIVO;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoCtned.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmProyectoCtned.FEC_ACT;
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

        public Dictionary<string, object> prd_check_version_ctned(T_GENM_PROYECTO_CTNED oGenmProyectoCtned)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_check_version_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proyecto_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoCtned.ID_PROYECTO_CTNED;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoCtned.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmProyectoCtned.FEC_ACT;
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

        public Dictionary<string, object> prd_copiar_proyecto_ctned(T_GENM_PROYECTO_CTNED oGenmProyectoCtned)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_copiar_proyecto_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proyecto_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoCtned.ID_PROYECTO_CTNED;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmProyectoCtned.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oGenmProyectoCtned.FEC_REG;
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

        public List<T_MAE_PRIORIDAD_CTNED> prd_select_prioridad_ctned()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_select_prioridad_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("Out_Cur_Prioridad_Ctned", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_PRIORIDAD_CTNED> lPrioridad = new List<T_MAE_PRIORIDAD_CTNED>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var objPrioridad = new T_MAE_PRIORIDAD_CTNED();
                        objPrioridad.ID_PRIORIDAD_CTNED = Convert.ToInt32(dr["ID_PRIORIDAD_CTNED"]);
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

        public List<T_MAE_PRIORIDAD_CTNED> prd_pagina_prioridad_ctned(T_MAE_PRIORIDAD_CTNED objPrioridad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_pagina_prioridad_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = objPrioridad.DESCRIPCION;
                    cmd.Parameters.Add("Out_Cur_Prioridad_Ctned", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = objPrioridad.CantRegxPag;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = objPrioridad.Pagina;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_PRIORIDAD_CTNED> lPrioridad = new List<T_MAE_PRIORIDAD_CTNED>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oPrioridad = new T_MAE_PRIORIDAD_CTNED();
                        oPrioridad.ID_PRIORIDAD_CTNED = Convert.ToInt32(dr["ID_PRIORIDAD_CTNED"]);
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

        public T_MAE_PRIORIDAD_CTNED prd_obtener_prioridad_ctned(int ID_PRIORIDAD_CTNED)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_obtener_prioridad_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Prioridad_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PRIORIDAD_CTNED;
                    cmd.Parameters.Add("Out_Cur_Prioridad_Ctned", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_PRIORIDAD_CTNED objPrioridad = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        objPrioridad = new T_MAE_PRIORIDAD_CTNED();
                        objPrioridad.ID_PRIORIDAD_CTNED = Convert.ToInt32(dr["ID_PRIORIDAD_CTNED"]);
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

        public Dictionary<string, object> prd_inserta_prioridad_ctned(T_MAE_PRIORIDAD_CTNED objPrioridad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_inserta_prioridad_ctned", cn))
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

        public Dictionary<string, object> prd_modifica_prioridad_ctned(T_MAE_PRIORIDAD_CTNED objPrioridad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_modifica_prioridad_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Prioridad_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = objPrioridad.ID_PRIORIDAD_CTNED;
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

        public List<T_GENM_ACTIVIDAD_CTNED> prd_select_actividad_ctned(int ID_PROYECTO_CTNED, int VERSION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_select_actividad_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Proyecto_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PROYECTO_CTNED;
                    cmd.Parameters.Add("In_Version", OracleDbType.Int32, ParameterDirection.Input).Value = VERSION;
                    cmd.Parameters.Add("Out_Cur_Actividad_Ctned", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_ACTIVIDAD_CTNED> lGenmActividadCtned = new List<T_GENM_ACTIVIDAD_CTNED>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oGenmActividadCtned = new T_GENM_ACTIVIDAD_CTNED();
                        oGenmActividadCtned.ID_ACTIVIDAD_CTNED = Convert.ToInt32(dr["ID_ACTIVIDAD_CTNED"]);
                        oGenmActividadCtned.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oGenmActividadCtned.FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]);
                        oGenmActividadCtned.FECHA_FINAL = DataUtil.ObjectToDateTime(dr["FECHA_FINAL"]);
                        oGenmActividadCtned.DURACION = DataUtil.ObjectToInt32(dr["DURACION"]);
                        oGenmActividadCtned.PROGRESO = DataUtil.ObjectToDecimal(dr["PROGRESO"]);
                        oGenmActividadCtned.ORDENADOR = DataUtil.ObjectToInt32(dr["ORDENADOR"]);
                        oGenmActividadCtned.TIPO = DataUtil.ObjectToString(dr["TIPO"]);
                        oGenmActividadCtned.VERSION = DataUtil.ObjectToInt32(dr["VERSION"]);
                        oGenmActividadCtned.P_ID_ACTIVIDAD_CTNED = DataUtil.ObjectToInt32(dr["P_ID_ACTIVIDAD_CTNED"]);
                        oGenmActividadCtned.ID_RECURSO_CTNED = DataUtil.ObjectToInt32(dr["ID_RECURSO_CTNED"]);
                        lGenmActividadCtned.Add(oGenmActividadCtned);
                    }

                    cn.Close();

                    return lGenmActividadCtned;
                }
            }
        }

        #region Update ctned tasks

        public Dictionary<string, object> prd_inserta_actividad_ctned(T_GENM_ACTIVIDAD_CTNED oGenmActividadCtned)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_inserta_actividad_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proyecto_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadCtned.ID_PROYECTO_CTNED;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmActividadCtned.DESCRIPCION;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = oGenmActividadCtned.FECHA_INICIO;
                    cmd.Parameters.Add("In_Duracion", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadCtned.DURACION;
                    cmd.Parameters.Add("In_Progeso", OracleDbType.Decimal, ParameterDirection.Input).Value = oGenmActividadCtned.PROGRESO;
                    cmd.Parameters.Add("In_Tipo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmActividadCtned.TIPO;
                    cmd.Parameters.Add("In_P_Id_Actividad_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadCtned.P_ID_ACTIVIDAD_CTNED;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadCtned.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oGenmActividadCtned.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[9].Value.ToString())));
                    result.Add("message", cmd.Parameters[10].Value);

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_modifica_actividad_ctned(T_GENM_ACTIVIDAD_CTNED oGenmActividadCtned)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_modifica_actividad_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadCtned.ID_ACTIVIDAD_CTNED;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmActividadCtned.DESCRIPCION;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = oGenmActividadCtned.FECHA_INICIO;
                    cmd.Parameters.Add("In_Duracion", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadCtned.DURACION;
                    cmd.Parameters.Add("In_Progeso", OracleDbType.Decimal, ParameterDirection.Input).Value = oGenmActividadCtned.PROGRESO;
                    cmd.Parameters.Add("In_Tipo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmActividadCtned.TIPO;
                    cmd.Parameters.Add("In_P_Id_Actividad_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadCtned.P_ID_ACTIVIDAD_CTNED;
                    cmd.Parameters.Add("In_Id_Recurso_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadCtned.ID_RECURSO_CTNED;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadCtned.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmActividadCtned.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[9].Value.ToString())));
                    result.Add("message", cmd.Parameters[10].Value);

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_elimina_actividad_ctned(T_GENM_ACTIVIDAD_CTNED oGenmActividadCtned)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_elimina_actividad_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadCtned.ID_ACTIVIDAD_CTNED;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadCtned.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmActividadCtned.FEC_ACT;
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

        public Dictionary<string, object> prd_ordena_actividad_ctned(T_GENM_ACTIVIDAD_CTNED oGenmActividadCtned)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_ordena_actividad_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadCtned.ID_ACTIVIDAD_CTNED;
                    cmd.Parameters.Add("In_Destino", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmActividadCtned.DESTINO;
                    cmd.Parameters.Add("In_Ordenador", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadCtned.ORDENADOR; 
                    cmd.Parameters.Add("In_P_Id_Actividad_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadCtned.P_ID_ACTIVIDAD_CTNED;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmActividadCtned.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmActividadCtned.FEC_ACT;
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

        public List<T_GENM_ENLACE_CTNED> prd_select_enlace_ctned(int ID_PROYECTO_CTNED)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_select_enlace_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Proyecto_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PROYECTO_CTNED;
                    cmd.Parameters.Add("Out_Cur_Enlace_Ctned", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_ENLACE_CTNED> lGenmEnlaceCtned = new List<T_GENM_ENLACE_CTNED>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oGenmEnlaceCtned = new T_GENM_ENLACE_CTNED();
                        oGenmEnlaceCtned.ID_ENLACE_CTNED = Convert.ToInt32(dr["ID_ENLACE_CTNED"]);
                        oGenmEnlaceCtned.TIPO = DataUtil.ObjectToString(dr["TIPO"]);
                        oGenmEnlaceCtned.ID_ACTIVIDAD_ORIGEN_CTNED = DataUtil.ObjectToInt32(dr["ID_ACTIVIDAD_ORIGEN_CTNED"]);
                        oGenmEnlaceCtned.ID_ACTIVIDAD_DESTINO_CTNED = DataUtil.ObjectToInt32(dr["ID_ACTIVIDAD_DESTINO_CTNED"]);
                        lGenmEnlaceCtned.Add(oGenmEnlaceCtned);
                    }

                    cn.Close();

                    return lGenmEnlaceCtned;
                }
            }
        }

        #region Update ctned links

        public Dictionary<string, object> prd_inserta_enlace_ctned(T_GENM_ENLACE_CTNED oGenmEnlaceCtned)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_inserta_enlace_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proyecto_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmEnlaceCtned.ID_PROYECTO_CTNED;
                    cmd.Parameters.Add("In_Tipo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmEnlaceCtned.TIPO;
                    cmd.Parameters.Add("In_Id_Actividad_Origen_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmEnlaceCtned.ID_ACTIVIDAD_ORIGEN_CTNED;
                    cmd.Parameters.Add("In_Id_Actividad_Destino_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmEnlaceCtned.ID_ACTIVIDAD_DESTINO_CTNED;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmEnlaceCtned.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oGenmEnlaceCtned.FEC_REG;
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

        public Dictionary<string, object> prd_modifica_enlace_ctned(T_GENM_ENLACE_CTNED oGenmEnlaceCtned)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_modifica_enlace_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Enlace_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmEnlaceCtned.ID_ENLACE_CTNED;
                    cmd.Parameters.Add("In_Tipo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmEnlaceCtned.TIPO;
                    cmd.Parameters.Add("In_Id_Actividad_Origen_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmEnlaceCtned.ID_ACTIVIDAD_ORIGEN_CTNED;
                    cmd.Parameters.Add("In_Id_Actividad_Destino_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmEnlaceCtned.ID_ACTIVIDAD_DESTINO_CTNED;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmEnlaceCtned.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmEnlaceCtned.FEC_ACT;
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

        public Dictionary<string, object> prd_elimina_enlace_ctned(T_GENM_ENLACE_CTNED oGenmEnlaceCtned)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_elimina_enlace_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Enlace_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmEnlaceCtned.ID_ENLACE_CTNED;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmEnlaceCtned.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmEnlaceCtned.FEC_ACT;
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

        public List<T_GENM_ARCHIVO_CTNED> prd_pagina_archivo_ctned(T_GENM_ARCHIVO_CTNED oGenmArchivoCtned)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_pagina_archivo_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Elemento_Ctned", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoCtned.ID_ELEMENTO_CTNED;
                    cmd.Parameters.Add("In_Tipo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoCtned.TIPO;
                    cmd.Parameters.Add("Out_Cur_Archivo_Ctned", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivoCtned.CantRegxPag;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivoCtned.Pagina;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_ARCHIVO_CTNED> lGenmArchivoCtned = new List<T_GENM_ARCHIVO_CTNED>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_ARCHIVO_CTNED objGenmArchivoCtned = new T_GENM_ARCHIVO_CTNED();
                        objGenmArchivoCtned.ID_ARCHIVO_CTNED = Convert.ToInt32(dr["ID_ARCHIVO_CTNED"]);
                        objGenmArchivoCtned.ID_ELEMENTO_CTNED = Convert.ToInt32(dr["ID_ELEMENTO_CTNED"]);
                        objGenmArchivoCtned.IDENTIFICADOR = DataUtil.ObjectToString(dr["IDENTIFICADOR"]);
                        objGenmArchivoCtned.NOMBRE = DataUtil.ObjectToString(dr["NOMBRE"]);
                        objGenmArchivoCtned.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        objGenmArchivoCtned.TIPO = DataUtil.ObjectToString(dr["TIPO"]);
                        objGenmArchivoCtned.FECHA_ARCHIVO = DataUtil.DateToStrDMY(dr["FEC_REG"]);
                        objGenmArchivoCtned.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString());
                        lGenmArchivoCtned.Add(objGenmArchivoCtned);
                    }

                    cn.Close();
                    return lGenmArchivoCtned;
                }
            }
        }

        #region files

        public Dictionary<string, object> prd_inserta_archivo_ctned(T_GENM_ARCHIVO_CTNED oGenmArchivoCtned)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_inserta_archivo_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Elemento_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivoCtned.ID_ELEMENTO_CTNED;
                    cmd.Parameters.Add("In_Identificador", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoCtned.IDENTIFICADOR;
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoCtned.NOMBRE;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoCtned.DESCRIPCION;
                    cmd.Parameters.Add("In_Tipo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivoCtned.TIPO;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivoCtned.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oGenmArchivoCtned.FEC_REG;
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

        public Dictionary<string, object> prd_elimina_archivo_ctned(T_GENM_ARCHIVO_CTNED oGenmArchivoCtned)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_elimina_archivo_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Archivo_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivoCtned.ID_ARCHIVO_CTNED;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivoCtned.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmArchivoCtned.FEC_ACT;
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

        public List<T_GENM_RECURSO_CTNED> prd_select_recurso_ctned(int ID_PROYECTO_CTNED)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_select_recurso_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Proyecto_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PROYECTO_CTNED;
                    cmd.Parameters.Add("Out_Cur_Recurso_Ctned", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RECURSO_CTNED> lGenmRecursoCtned = new List<T_GENM_RECURSO_CTNED>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oGenmRecursoCtned = new T_GENM_RECURSO_CTNED();
                        oGenmRecursoCtned.ID_RECURSO_CTNED = Convert.ToInt32(dr["ID_RECURSO_CTNED"]);
                        oGenmRecursoCtned.ID_PROYECTO_CTNED = Convert.ToInt32(dr["ID_PROYECTO_CTNED"]);
                        oGenmRecursoCtned.ID_TRABAJADOR = Convert.ToInt32(dr["ID_TRABAJADOR"]);
                        oGenmRecursoCtned.LOGIN = Convert.ToString(dr["LOGIN"]);
                        oGenmRecursoCtned.TRABAJADOR = Convert.ToString(dr["TRABAJADOR"]);
                        oGenmRecursoCtned.TIPO = DataUtil.ObjectToString(dr["TIPO"]);
                        oGenmRecursoCtned.FEC_REG = DataUtil.ObjectToDateTime(dr["FEC_REG"]);
                        oGenmRecursoCtned.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        lGenmRecursoCtned.Add(oGenmRecursoCtned);
                    }

                    cn.Close();

                    return lGenmRecursoCtned;
                }
            }
        }

        #region recursos

        public List<T_GENM_RECURSO_CTNED> prd_pagina_recurso_ctned(T_GENM_RECURSO_CTNED oGenmRecursoCtned)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_pagina_recurso_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Proyecto_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmRecursoCtned.ID_PROYECTO_CTNED;
                    cmd.Parameters.Add("Out_Cur_Recurso_Ctned", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmRecursoCtned.CantRegxPag;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmRecursoCtned.Pagina;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RECURSO_CTNED> lGenmRecursoCtned = new List<T_GENM_RECURSO_CTNED>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var objGenmRecursoCtned = new T_GENM_RECURSO_CTNED();
                        objGenmRecursoCtned.ID_RECURSO_CTNED = Convert.ToInt32(dr["ID_RECURSO_CTNED"]);
                        objGenmRecursoCtned.ID_PROYECTO_CTNED = Convert.ToInt32(dr["ID_PROYECTO_CTNED"]);
                        objGenmRecursoCtned.ID_TRABAJADOR = Convert.ToInt32(dr["ID_TRABAJADOR"]);
                        objGenmRecursoCtned.TRABAJADOR = DataUtil.ObjectToString(dr["TRABAJADOR"]);
                        objGenmRecursoCtned.TIPO = DataUtil.ObjectToString(dr["TIPO"]);
                        objGenmRecursoCtned.FEC_REG = DataUtil.ObjectToDateTime(dr["FEC_REG"]);
                        objGenmRecursoCtned.FEC_ACT = DataUtil.ObjectToDateTime(dr["FEC_ACT"]);
                        objGenmRecursoCtned.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        objGenmRecursoCtned.TotalVirtual = Convert.ToInt32(cmd.Parameters[2].Value.ToString());
                        lGenmRecursoCtned.Add(objGenmRecursoCtned);
                    }

                    cn.Close();

                    return lGenmRecursoCtned;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_recurso_ctned(T_GENM_RECURSO_CTNED oGenmRecursoCtned)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_inserta_recurso_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proyecto_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmRecursoCtned.ID_PROYECTO_CTNED;
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmRecursoCtned.ID_TRABAJADOR;
                    cmd.Parameters.Add("In_Tipo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmRecursoCtned.TIPO;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmRecursoCtned.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oGenmRecursoCtned.FEC_REG;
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

        public Dictionary<string, object> prd_elimina_recurso_ctned(T_GENM_RECURSO_CTNED oGenmRecursoCtned)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_elimina_recurso_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Recurso_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmRecursoCtned.ID_RECURSO_CTNED;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmRecursoCtned.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmRecursoCtned.FEC_ACT;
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

        public List<T_GENM_LECCION_CTNED> prd_select_leccion_ctned(int ID_PROYECTO_CTNED)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_select_leccion_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Proyecto_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PROYECTO_CTNED;
                    cmd.Parameters.Add("Out_Cur_Leccion_Ctned", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_LECCION_CTNED> lGenmLeccionCtned = new List<T_GENM_LECCION_CTNED>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oGenmLeccionCtned = new T_GENM_LECCION_CTNED();
                        oGenmLeccionCtned.ID_LECCION_CTNED = Convert.ToInt32(dr["ID_LECCION_CTNED"]);
                        oGenmLeccionCtned.ID_PROYECTO_CTNED = Convert.ToInt32(dr["ID_PROYECTO_CTNED"]);
                        oGenmLeccionCtned.ID_RECURSO_CTNED = Convert.ToInt32(dr["ID_RECURSO_CTNED"]);
                        oGenmLeccionCtned.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oGenmLeccionCtned.FEC_REG = DataUtil.ObjectToDateTime(dr["FEC_REG"]);
                        oGenmLeccionCtned.FEC_ACT = DataUtil.ObjectToDateTime(dr["FEC_ACT"]);
                        oGenmLeccionCtned.ID_TRABAJADOR = Convert.ToInt32(dr["ID_TRABAJADOR"]);
                        oGenmLeccionCtned.TRABAJADOR = DataUtil.ObjectToString(dr["TRABAJADOR"]);
                        oGenmLeccionCtned.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        lGenmLeccionCtned.Add(oGenmLeccionCtned);
                    }

                    cn.Close();

                    return lGenmLeccionCtned;
                }
            }
        }

        public T_GENM_LECCION_CTNED prd_obtener_leccion_ctned(int ID_LECCION_CTNED)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_obtener_leccion_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Leccion_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = ID_LECCION_CTNED;
                    cmd.Parameters.Add("Out_Cur_Leccion_Ctned", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_LECCION_CTNED oGenmLeccionCtned = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        oGenmLeccionCtned = new T_GENM_LECCION_CTNED();
                        oGenmLeccionCtned.ID_LECCION_CTNED = Convert.ToInt32(dr["ID_LECCION_CTNED"]);
                        oGenmLeccionCtned.ID_PROYECTO_CTNED = Convert.ToInt32(dr["ID_PROYECTO_CTNED"]);
                        oGenmLeccionCtned.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oGenmLeccionCtned.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return oGenmLeccionCtned;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_leccion_ctned(T_GENM_LECCION_CTNED oGenmLeccionCtned)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_inserta_leccion_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proyecto_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmLeccionCtned.ID_PROYECTO_CTNED;
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmLeccionCtned.ID_TRABAJADOR;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmLeccionCtned.DESCRIPCION;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmLeccionCtned.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oGenmLeccionCtned.FEC_REG;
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

        public Dictionary<string, object> prd_modifica_leccion_ctned(T_GENM_LECCION_CTNED oGenmLeccionCtned)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PROYECTO_CTNED.prd_modifica_leccion_ctned", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Leccion_Ctned", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmLeccionCtned.ID_LECCION_CTNED;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmLeccionCtned.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oGenmLeccionCtned.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmLeccionCtned.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmLeccionCtned.FEC_ACT;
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
    }
}
