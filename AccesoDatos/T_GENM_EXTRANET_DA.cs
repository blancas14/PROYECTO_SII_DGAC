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
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_EXTRANET_DA : BaseConexion
    {
        public List<T_GENM_PERSONAL_AERONAUTICO> prd_pagina_personal_aeronautico(T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO, int page = 1, int pageSize = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.SP_PAGINA_PERSONAL_AERONAUTICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_PERSONAL_AERONAUTICO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Int32, ParameterDirection.Input).Value = pageSize;

                    cmd.Parameters.Add("IN_ID_TIPO_DOCUMENTO", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_DOCUMENTO;
                    cmd.Parameters.Add("IN_NRO_DOCUMENTO", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.NUMERO_DOCUMENTO ?? "";
                    //cmd.Parameters.Add("IN_APELLIDOS", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.APELLIDOS ?? "";
                    cmd.Parameters.Add("IN_NOMBRE_COMPLETO", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.NOMBRE_COMPLETO ?? "";
                    cmd.Parameters.Add("IN_ID_PERSONA_JURIDICA", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("IN_ID_TIPO_FUNCION", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_FUNCION;
                    cmd.Parameters.Add("IN_FLG_VIGENTE", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_GENM_PERSONAL_AERONAUTICO.FLG_VIGENTE);
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONAL_AERONAUTICO> l_GENM_PERSONAL_AERONAUTICO = new List<T_GENM_PERSONAL_AERONAUTICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONAL_AERONAUTICO obj_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO();
                        obj_GENM_PERSONAL_AERONAUTICO.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONAL_AERONAUTICO"]), VariablesWeb.AuthKey);
                        obj_GENM_PERSONAL_AERONAUTICO.ID_PERSONAL_AERONAUTICO = DataUtil.ObjectToInt(dr["ID_PERSONAL_AERONAUTICO"]);
                        obj_GENM_PERSONAL_AERONAUTICO.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        obj_GENM_PERSONAL_AERONAUTICO.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        obj_GENM_PERSONAL_AERONAUTICO.XNUMERO_DOCUMENTO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]), VariablesWeb.AuthKey);
                        obj_GENM_PERSONAL_AERONAUTICO.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        obj_GENM_PERSONAL_AERONAUTICO.XFECHA_NACIMIENTO = DataUtil.DateToStrDMY(dr["FECHA_NACIMIENTO"]);
                        obj_GENM_PERSONAL_AERONAUTICO.DESC_TIPO_GENERO = DataUtil.ObjectToString(dr["DESC_TIPO_GENERO"]);
                        obj_GENM_PERSONAL_AERONAUTICO.ARCHIVO_FOTO = DataUtil.ObjectToString(dr["ARCHIVO_FOTO"]);
                        obj_GENM_PERSONAL_AERONAUTICO.ARCHIVO_FIRMA = DataUtil.ObjectToString(dr["ARCHIVO_FIRMA"]);
                        obj_GENM_PERSONAL_AERONAUTICO.XFECHA_INICIO = DataUtil.ObjectToString(dr["FECHA_INICIO"]);
                        obj_GENM_PERSONAL_AERONAUTICO.XFECHA_TERMINO = DataUtil.ObjectToString(dr["FECHA_TERMINO"]);
                        obj_GENM_PERSONAL_AERONAUTICO.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        obj_GENM_PERSONAL_AERONAUTICO.TotalVirtual = Convert.ToInt32(cmd.Parameters[1].Value.ToString());

                        l_GENM_PERSONAL_AERONAUTICO.Add(obj_GENM_PERSONAL_AERONAUTICO);
                    }

                    cn.Close();

                    return l_GENM_PERSONAL_AERONAUTICO;
                }
            }
        }

        public T_GENM_PERSONAL_AERONAUTICO prd_sel_rpt_licencia_hab(string XID_PERSONAL_AERONAUTICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.PRD_SEL_RPT_LICENCIA_HAB", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("Out_Cur_Personal_Aeronautico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vinculo_Laboral", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Evaluacion_Lic", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion_Lic", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Evaluacion_Hab", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Personal_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey)); ;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO();
                    o_GENM_PERSONAL_AERONAUTICO.l_GEND_VINCULO_LABORAL = new List<T_GEND_VINCULO_LABORAL_PJ_PA>();
                    o_GENM_PERSONAL_AERONAUTICO.l_GENM_LICENCIA = new List<T_GENM_LICENCIA>();
                    o_GENM_PERSONAL_AERONAUTICO.l_GENM_EVALUACION_LIC = new List<T_GENM_EVALUACION_LIC>();
                    o_GENM_PERSONAL_AERONAUTICO.l_GENM_HABILITACION_LIC = new List<T_GENM_HABILITACION_LIC>();
                    o_GENM_PERSONAL_AERONAUTICO.l_GENM_EVALUACION_HAB = new List<T_GENM_EVALUACION_HABILITACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_PERSONAL_AERONAUTICO.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(dr["ID_PERSONAL_AERONAUTICO"]);
                        o_GENM_PERSONAL_AERONAUTICO.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.ARCHIVO_FOTO = DataUtil.ObjectToString(dr["ARCHIVO_FOTO"]);
                        o_GENM_PERSONAL_AERONAUTICO.ARCHIVO_FIRMA = DataUtil.ObjectToString(dr["ARCHIVO_FIRMA"]);
                        o_GENM_PERSONAL_AERONAUTICO.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString();
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_VINCULO_LABORAL_PJ_PA o_GEND_VINCULO_LABORAL = new T_GEND_VINCULO_LABORAL_PJ_PA();
                        o_GEND_VINCULO_LABORAL.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_GEND_VINCULO_LABORAL.DESCRIPCION_FUNCION = dr["DESCRIPCION_FUNCION"].ToString();
                        o_GEND_VINCULO_LABORAL.XFECHA_INICIO = dr["FECHA_INICIO"].ToString();
                        o_GEND_VINCULO_LABORAL.XFECHA_TERMINO = dr["FECHA_TERMINO"].ToString();
                        o_GEND_VINCULO_LABORAL.ESTADO = dr["ESTADO"].ToString();

                        o_GENM_PERSONAL_AERONAUTICO.l_GEND_VINCULO_LABORAL.Add(o_GEND_VINCULO_LABORAL);
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_LICENCIA o_GENM_LICENCIA = new T_GENM_LICENCIA();
                        o_GENM_LICENCIA.ID_LICENCIA = Convert.ToInt32(dr["ID_LICENCIA"]);
                        o_GENM_LICENCIA.XID_LICENCIA = CShrapEncryption.EncryptString(dr["ID_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_LICENCIA.NRO_LICENCIA = dr["NRO_LICENCIA"].ToString();
                        o_GENM_LICENCIA.NRO_LEGAJO = dr["NRO_LEGAJO"].ToString();
                        o_GENM_LICENCIA.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_LICENCIA.TIPO_LICENCIA = dr["TIPO_LICENCIA"].ToString();
                        o_GENM_LICENCIA.FECHA_EXPEDICION = dr["FECHA_EXPEDICION"].ToString();
                        o_GENM_LICENCIA.OBSERVACION = dr["OBSERVACION"].ToString();
                        o_GENM_LICENCIA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString()));
                        o_GENM_LICENCIA.FLG_SUSPENCION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SUSPENCION"].ToString()));
                        o_GENM_LICENCIA.FLG_HISTORICO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_HISTORICO"].ToString()));
                        o_GENM_LICENCIA.FLG_CONVALIDACION_LICENCIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CONVALIDACION_LICENCIA"].ToString()));
                        o_GENM_LICENCIA.XFECHA_SUSPENCION = dr["FECHA_SUSPENCION"].ToString();
                        o_GENM_LICENCIA.MOTIVO_SUSPENCION = dr["MOTIVO_SUSPENCION"].ToString();
                        o_GENM_LICENCIA.FLG_SIN_RESTRICCION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SIN_RESTRICCION"].ToString()));
                        o_GENM_LICENCIA.TIPO_RESTRICCION = dr["TIPO_RESTRICCION"].ToString();
                        o_GENM_LICENCIA.ESTADO_CARD = dr["ESTADO_CARD"].ToString();
                        o_GENM_LICENCIA.FLG_ACU_HORA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ACU_HORA"].ToString()));
                        o_GENM_LICENCIA.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString(), VariablesWeb.AuthKey); ;

                        o_GENM_PERSONAL_AERONAUTICO.l_GENM_LICENCIA.Add(o_GENM_LICENCIA);
                    }

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_EVALUACION_LIC o_GENM_EVALUACION_LIC = new T_GENM_EVALUACION_LIC();
                        o_GENM_EVALUACION_LIC.ID_LICENCIA = Convert.ToInt32(dr["ID_LICENCIA"]);
                        o_GENM_EVALUACION_LIC.TIPO_EVALUACION = dr["TIPO_EVALUACION"].ToString();
                        o_GENM_EVALUACION_LIC.XFECHA_PROX_EVALUACION = dr["FECHA_EVALUACION"].ToString();
                        o_GENM_EVALUACION_LIC.XFECHA_EXPEDICION = dr["FECHA_EXPEDICION"].ToString();
                        o_GENM_EVALUACION_LIC.XFECHA_VENCIMIENTO = dr["FECHA_VENCIMIENTO"].ToString();
                        o_GENM_EVALUACION_LIC.XFECHA_PRORROGA = dr["FECHA_PRORROGA"].ToString();

                        o_GENM_PERSONAL_AERONAUTICO.l_GENM_EVALUACION_LIC.Add(o_GENM_EVALUACION_LIC);
                    }

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_HABILITACION_LIC o_GENM_HABILITACION_LIC = new T_GENM_HABILITACION_LIC();
                        o_GENM_HABILITACION_LIC.ID_LICENCIA = Convert.ToInt32(dr["ID_LICENCIA"]);
                        o_GENM_HABILITACION_LIC.ID_HABILITACION_LIC = Convert.ToInt32(dr["ID_HABILITACION_LIC"]);
                        o_GENM_HABILITACION_LIC.TIPO_HABILITACION = dr["TIPO_HABILITACION"].ToString();
                        o_GENM_HABILITACION_LIC.XFECHA_EXPEDICION = dr["FECHA_EXPEDICION"].ToString();
                        o_GENM_HABILITACION_LIC.OBSERVACION = dr["OBSERVACION"].ToString();
                        o_GENM_HABILITACION_LIC.FLG_SUSPENCION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SUSPENCION"].ToString()));
                        o_GENM_HABILITACION_LIC.NRO_ORDEN = DataUtil.ObjectToInt32(dr["NRO_ORDEN"]);
                        o_GENM_HABILITACION_LIC.XFECHA_SUSPENCION = dr["FECHA_SUSPENCION"].ToString();
                        o_GENM_HABILITACION_LIC.MOTIVO_SUSPENCION = dr["MOTIVO_SUSPENCION"].ToString();

                        o_GENM_PERSONAL_AERONAUTICO.l_GENM_HABILITACION_LIC.Add(o_GENM_HABILITACION_LIC);
                    }

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_GENM_EVALUACION_HABILITACION o_GENM_EVALUACION_HAB = new T_GENM_EVALUACION_HABILITACION();
                        o_GENM_EVALUACION_HAB.ID_HABILITACION_LIC = Convert.ToInt32(dr["ID_HABILITACION_LIC"]);
                        o_GENM_EVALUACION_HAB.TIPO_EVALUACION = dr["TIPO_EVALUACION"].ToString();
                        o_GENM_EVALUACION_HAB.XFECHA_PROX_EVALUACION = dr["FECHA_EVALUACION"].ToString();
                        o_GENM_EVALUACION_HAB.XFECHA_EXPEDICION = dr["FECHA_EXPEDICION"].ToString();
                        o_GENM_EVALUACION_HAB.XFECHA_VENCIMIENTO = dr["FECHA_VENCIMIENTO"].ToString();
                        o_GENM_EVALUACION_HAB.XFECHA_PRORROGA = dr["FECHA_PRORROGA"].ToString();

                        o_GENM_PERSONAL_AERONAUTICO.l_GENM_EVALUACION_HAB.Add(o_GENM_EVALUACION_HAB);
                    }

                    cn.Close();

                    return o_GENM_PERSONAL_AERONAUTICO;
                }
            }
        }

        public List<T_GEND_VINCULO_LABORAL_PJ_PA> prd_sel_pag_vinculo_laboral(T_GEND_VINCULO_LABORAL_PJ_PA o_GEND_VINCULO_LABORAL_PJ_PA, int page = 1, int pageSize = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.SP_PAGINA_VINCULO_LABORAL", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Personal_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GEND_VINCULO_LABORAL_PJ_PA.XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_GEND_VINCULO_LABORAL_PJ_PA.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("Out_Cur_Vinculo_Laboral", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = pageSize;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_VINCULO_LABORAL_PJ_PA> l_GEND_VINCULO_LABORAL_PJ_PA = new List<T_GEND_VINCULO_LABORAL_PJ_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_VINCULO_LABORAL_PJ_PA o_TGEND_VINCULO_LABORAL_PJ_PA = new T_GEND_VINCULO_LABORAL_PJ_PA();
                        o_TGEND_VINCULO_LABORAL_PJ_PA.XID_VINCULO_LABORAL_PJ_PA = CShrapEncryption.EncryptString(dr["ID_VINCULO_LABORAL_PJ_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_VINCULO_LABORAL_PJ_PA.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_VINCULO_LABORAL_PJ_PA.XID_TIPO_FUNCION = CShrapEncryption.EncryptString(dr["ID_TIPO_FUNCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_VINCULO_LABORAL_PJ_PA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGEND_VINCULO_LABORAL_PJ_PA.DESCRIPCION_FUNCION = dr["DESCRIPCION_FUNCION"].ToString().Trim();
                        o_TGEND_VINCULO_LABORAL_PJ_PA.XFECHA_INICIO = dr["FECHA_INICIO"].ToString().Trim();
                        o_TGEND_VINCULO_LABORAL_PJ_PA.XFECHA_TERMINO = dr["FECHA_TERMINO"].ToString().Trim();
                        o_TGEND_VINCULO_LABORAL_PJ_PA.ESTADO = dr["ESTADO"].ToString().Trim();
                        o_TGEND_VINCULO_LABORAL_PJ_PA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGEND_VINCULO_LABORAL_PJ_PA.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());

                        o_TGEND_VINCULO_LABORAL_PJ_PA.OBSERVACION = DataUtil.ObjectToString(dr["OBSERVACION"]);
                        o_TGEND_VINCULO_LABORAL_PJ_PA.FLG_APROBADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_APROBADO"].ToString().Trim()));
                        o_TGEND_VINCULO_LABORAL_PJ_PA.FLG_TERMINADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_TERMINADO"].ToString().Trim()));
                        o_TGEND_VINCULO_LABORAL_PJ_PA.NOMBRE = DataUtil.ObjectToString(dr["NOMBRE"]);
                        o_TGEND_VINCULO_LABORAL_PJ_PA.FICHA = DataUtil.ObjectToString(dr["FICHA"]);
                        o_TGEND_VINCULO_LABORAL_PJ_PA.TOMO = DataUtil.ObjectToString(dr["TOMO"]);
                        o_TGEND_VINCULO_LABORAL_PJ_PA.TIPO_LICENCIA = DataUtil.ObjectToString(dr["TIPO_LICENCIA"]);
                        o_TGEND_VINCULO_LABORAL_PJ_PA.FLG_EXTRANET = Convert.ToBoolean(Convert.ToInt16(dr["FLG_EXTRANET"].ToString().Trim()));

                        l_GEND_VINCULO_LABORAL_PJ_PA.Add(o_TGEND_VINCULO_LABORAL_PJ_PA);
                    }

                    cn.Close();
                    return l_GEND_VINCULO_LABORAL_PJ_PA;
                }
            }
        }
    }
}
