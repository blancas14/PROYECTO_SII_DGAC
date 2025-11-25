using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GEND_ACTIVIDAD_INFORME_DA : BaseConexion
    {
        //public List<T_GEND_ACTIVIDAD_INFORME> prd_Search_Actividad_Informe(T_GEND_ACTIVIDAD_INFORME p_Gend_Actividad_Informe, int NumPag, int CantRegxPag)
        //{
        //    using (OracleConnection cn = new OracleConnection(cadena))
        //    {
        //        using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI_V2.PRD_SEARCH_ACTIVIDAD_INFORME", cn))
        //        {
        //            cmd.BindByName = true;
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.Clear();
        //            cmd.Parameters.Add("In_Cod_Categoria_RPAS", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Gend_Actividad_Informe.COD_CATEGORIA_RPAS;
        //            cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Gend_Actividad_Informe.DESCRIPCION;
        //            cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Gend_Actividad_Informe.FLG_ESTADO);
        //            cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
        //            cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
        //            cmd.Parameters.Add("Out_Cur_Actividad_Informe", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
        //            cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
        //            cn.Open();
        //            cmd.ExecuteNonQuery();
        //            OracleDataAdapter da = new OracleDataAdapter(cmd);

        //            List<T_GEND_ACTIVIDAD_INFORME> l_Gend_Actividad_Informe = new List<T_GEND_ACTIVIDAD_INFORME>();

        //            DataSet ds = new DataSet();
        //            da.Fill(ds);

        //            foreach (DataRow dr in ds.Tables[0].Rows)
        //            {
        //                T_GEND_ACTIVIDAD_INFORME o_Gend_Actividad_Informe = new T_GEND_ACTIVIDAD_INFORME();
        //                o_Gend_Actividad_Informe.XID_ACTIVIDAD_INFORME = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ACTIVIDAD_INFORME"]), VariablesWeb.AuthKey);
        //                o_Gend_Actividad_Informe.COD_CATEGORIA_RPAS = DataUtil.ObjectToString(dr["COD_CATEGORIA_RPAS"]);
        //                o_Gend_Actividad_Informe.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
        //                o_Gend_Actividad_Informe.NOTA_APROBATORIA = DataUtil.ObjectToInt(dr["NOTA_APROBATORIA"]);
        //                o_Gend_Actividad_Informe.ANOTACION = DataUtil.ObjectToString(dr["ANOTACION"]);
        //                o_Gend_Actividad_Informe.TIEMPO_TOTAL = DataUtil.ObjectToInt(dr["TIEMPO_TOTAL"]);
        //                o_Gend_Actividad_Informe.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
        //                o_Gend_Actividad_Informe.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[6].Value));
        //                l_Gend_Actividad_Informe.Add(o_Gend_Actividad_Informe);
        //            }

        //            cn.Close();

        //            return l_Gend_Actividad_Informe;
        //        }
        //    }
        //}

        public T_GEND_ACTIVIDAD_INFORME prd_Get_Actividad_Informe(string XID_ACTIVIDAD_INFORME)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI_V2.PRD_GET_ACTIVIDAD_INFORME", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad_Informe", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_ACTIVIDAD_INFORME, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Actividad_Informe", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_ACTIVIDAD_INFORME o_Gend_Actividad_Informe = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Gend_Actividad_Informe = new T_GEND_ACTIVIDAD_INFORME();
                        o_Gend_Actividad_Informe.XID_ACTIVIDAD_INFORME = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ACTIVIDAD_INFORME"]), VariablesWeb.AuthKey);
                        o_Gend_Actividad_Informe.XID_INFORME_OACI = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INFORME_OACI"]), VariablesWeb.AuthKey);
                        o_Gend_Actividad_Informe.ID_EST_ACTIVIDAD_OACI = DataUtil.ObjectToInt(dr["ID_EST_ACTIVIDAD_OACI"]);
                        o_Gend_Actividad_Informe.XID_EVIDENCIA_OACI = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVIDENCIA_OACI"]), VariablesWeb.AuthKey);
                        o_Gend_Actividad_Informe.XID_TRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TRABAJADOR"]), VariablesWeb.AuthKey);
                        o_Gend_Actividad_Informe.ITEM = DataUtil.ObjectToInt(dr["ITEM"]);
                        o_Gend_Actividad_Informe.ACTIVIDAD = DataUtil.ObjectToString(dr["ACTIVIDAD"]);
                        o_Gend_Actividad_Informe.ENTREGABLE = DataUtil.ObjectToString(dr["ENTREGABLE"]);
                        o_Gend_Actividad_Informe.XFECHA_PROGRAMA_INICIO = DataUtil.ObjectToString(dr["FECHA_PROGRAMA_INICIO"]);
                        o_Gend_Actividad_Informe.XFECHA_PROGRAMA_FINAL = DataUtil.ObjectToString(dr["FECHA_PROGRAMA_FINAL"]);
                        o_Gend_Actividad_Informe.XFECHA_CUMPLIDO = DataUtil.ObjectToString(dr["FECHA_CUMPLIDO"]);
                        o_Gend_Actividad_Informe.EVIDENCIA = DataUtil.ObjectToString(dr["EVIDENCIA"]);
                        o_Gend_Actividad_Informe.COMENTARIO = DataUtil.ObjectToString(dr["COMENTARIO"]);
                        o_Gend_Actividad_Informe.DESC_EST_ACTIVIDAD_OACI = DataUtil.ObjectToString(dr["DESC_EST_ACTIVIDAD_OACI"]);
                        o_Gend_Actividad_Informe.DESC_EVIDENCIA_OACI = DataUtil.ObjectToString(dr["DESC_EVIDENCIA_OACI"]);
                        o_Gend_Actividad_Informe.XFECHA_INFORME_INICIO = DataUtil.ObjectToString(dr["FECHA_INFORME_INICIO"]);
                        o_Gend_Actividad_Informe.XFECHA_INFORME_FINAL = DataUtil.ObjectToString(dr["FECHA_INFORME_FINAL"]);
                        o_Gend_Actividad_Informe.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Gend_Actividad_Informe;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Actividad_Informe(T_GEND_ACTIVIDAD_INFORME o_Gend_Actividad_Informe)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI_V2.PRD_INSERT_ACTIVIDAD_INFORME", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Informe_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Actividad_Informe.XID_INFORME_OACI, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Actividad_Informe.XID_TRABAJADOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Est_Actividad_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NumberReturnNull(o_Gend_Actividad_Informe.ID_EST_ACTIVIDAD_OACI);
                    cmd.Parameters.Add("in_Id_Evidencia_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Gend_Actividad_Informe.XID_EVIDENCIA_OACI, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Actividad", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Actividad_Informe.ACTIVIDAD;
                    cmd.Parameters.Add("In_Entregable", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Actividad_Informe.ENTREGABLE;
                    cmd.Parameters.Add("In_Fecha_Programa_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Actividad_Informe.XFECHA_PROGRAMA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Programa_Final", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Actividad_Informe.XFECHA_PROGRAMA_FINAL;
                    cmd.Parameters.Add("In_Fecha_Cumplido", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Actividad_Informe.XFECHA_CUMPLIDO;
                    cmd.Parameters.Add("In_Evidencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Actividad_Informe.EVIDENCIA;
                    cmd.Parameters.Add("In_Comentario", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Actividad_Informe.COMENTARIO;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Actividad_Informe.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Actividad_Informe.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_Update_Actividad_Informe(T_GEND_ACTIVIDAD_INFORME o_Gend_Actividad_Informe)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI_V2.PRD_UPDATE_ACTIVIDAD_INFORME", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Actividad_Informe", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Actividad_Informe.XID_ACTIVIDAD_INFORME, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Informe_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Actividad_Informe.XID_INFORME_OACI, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Actividad_Informe.XID_TRABAJADOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Est_Actividad_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NumberReturnNull(o_Gend_Actividad_Informe.ID_EST_ACTIVIDAD_OACI);
                    cmd.Parameters.Add("In_Id_Evidencia_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Gend_Actividad_Informe.XID_EVIDENCIA_OACI, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Actividad", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Actividad_Informe.ACTIVIDAD;
                    cmd.Parameters.Add("In_Entregable", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Actividad_Informe.ENTREGABLE;
                    cmd.Parameters.Add("In_Fecha_Programa_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Actividad_Informe.XFECHA_PROGRAMA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Programa_Final", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Actividad_Informe.XFECHA_PROGRAMA_FINAL;
                    cmd.Parameters.Add("In_Fecha_Cumplido", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Actividad_Informe.XFECHA_CUMPLIDO;
                    cmd.Parameters.Add("In_Evidencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Actividad_Informe.EVIDENCIA;
                    cmd.Parameters.Add("In_Comentario", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Actividad_Informe.COMENTARIO;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Actividad_Informe.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Actividad_Informe.FEC_ACT;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_Delete_Actividad_Informe(T_GEND_ACTIVIDAD_INFORME o_Gend_Actividad_Informe)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI_V2.PRD_DELETE_ACTIVIDAD_INFORME", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Actividad_Informe", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Actividad_Informe.XID_ACTIVIDAD_INFORME, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Actividad_Informe.XID_TRABAJADOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Actividad_Informe.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Actividad_Informe.FEC_ACT;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));

                    return result;
                }
            }
        }

        public List<T_GEND_ACTIVIDAD_INFORME> prd_Select_Actividad_Informe(string XID_INFORME_OACI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI_V2.PRD_SELECT_ACTIVIDAD_INFORME", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Informe_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_INFORME_OACI, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Actividad_Informe", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ACTIVIDAD_INFORME> l_Gend_Actividad_Informe = new List<T_GEND_ACTIVIDAD_INFORME>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACTIVIDAD_INFORME o_Gend_Actividad_Informe = new T_GEND_ACTIVIDAD_INFORME();
                        o_Gend_Actividad_Informe.XID_ACTIVIDAD_INFORME = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ACTIVIDAD_INFORME"]), VariablesWeb.AuthKey);
                        o_Gend_Actividad_Informe.XID_INFORME_OACI = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INFORME_OACI"]), VariablesWeb.AuthKey);
                        o_Gend_Actividad_Informe.XID_EVIDENCIA_OACI = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVIDENCIA_OACI"]), VariablesWeb.AuthKey);
                        o_Gend_Actividad_Informe.XID_TRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TRABAJADOR"]), VariablesWeb.AuthKey);
                        o_Gend_Actividad_Informe.ID_EST_ACTIVIDAD_OACI = DataUtil.ObjectToInt(dr["ID_EST_ACTIVIDAD_OACI"]);
                        o_Gend_Actividad_Informe.ITEM = DataUtil.ObjectToInt(dr["ITEM"]);
                        o_Gend_Actividad_Informe.ACTIVIDAD = DataUtil.ObjectToString(dr["ACTIVIDAD"]);
                        o_Gend_Actividad_Informe.ENTREGABLE = DataUtil.ObjectToString(dr["ENTREGABLE"]);
                        o_Gend_Actividad_Informe.XFECHA_PROGRAMA_INICIO = DataUtil.ObjectToString(dr["FECHA_PROGRAMA_INICIO"]);
                        o_Gend_Actividad_Informe.XFECHA_PROGRAMA_FINAL = DataUtil.ObjectToString(dr["FECHA_PROGRAMA_FINAL"]);
                        o_Gend_Actividad_Informe.XFECHA_CUMPLIDO = DataUtil.ObjectToString(dr["FECHA_CUMPLIDO"]);
                        o_Gend_Actividad_Informe.EVIDENCIA = DataUtil.ObjectToString(dr["EVIDENCIA"]);
                        o_Gend_Actividad_Informe.COMENTARIO = DataUtil.ObjectToString(dr["COMENTARIO"]);
                        o_Gend_Actividad_Informe.DESC_EST_ACTIVIDAD_OACI = DataUtil.ObjectToString(dr["DESC_EST_ACTIVIDAD_OACI"]);
                        o_Gend_Actividad_Informe.DESC_EVIDENCIA_OACI = DataUtil.ObjectToString(dr["DESC_EVIDENCIA_OACI"]);
                        o_Gend_Actividad_Informe.FLG_CUMPLIDO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_CUMPLIDO"]));
                        o_Gend_Actividad_Informe.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Actividad_Informe.Add(o_Gend_Actividad_Informe);
                    }

                    cn.Close();

                    return l_Gend_Actividad_Informe;
                }
            }
        }
    }
}
