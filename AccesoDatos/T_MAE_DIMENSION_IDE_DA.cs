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
    public class T_MAE_DIMENSION_IDE_DA : BaseConexion
    {
        public List<T_MAE_DIMENSION_IDE> prd_pag_lista_dimension(string DESCRIPCION, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_pagina_dimension_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro", OracleDbType.Varchar2, ParameterDirection.Input).Value = DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_DIMENSION_IDE> DimensionIDE = new List<T_MAE_DIMENSION_IDE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_DIMENSION_IDE o_DimensionIDE = new T_MAE_DIMENSION_IDE();
                        o_DimensionIDE.ID_DIMENSION_IDE = Convert.ToInt32(dr["ID_DIMENSION_IDE"]);
                        o_DimensionIDE.XID_DIMENSION_IDE = CShrapEncryption.EncryptString(dr["ID_DIMENSION_IDE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_DimensionIDE.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_DimensionIDE.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_DimensionIDE.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
                        DimensionIDE.Add(o_DimensionIDE);
                    }

                    cn.Close();
                    return DimensionIDE;
                }
            }
        }
        public T_MAE_DIMENSION_IDE prd_detalle_dimension(T_MAE_DIMENSION_IDE o_Dimension)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_detalle_dimension", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Dimension_IDE", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Dimension.XID_DIMENSION_IDE.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_DIMENSION_IDE DimensionIDE = null;


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        DimensionIDE = new T_MAE_DIMENSION_IDE();
                        DimensionIDE.XID_DIMENSION_IDE = CShrapEncryption.EncryptString(dr["ID_DIMENSION_IDE"].ToString(), VariablesWeb.AuthKey);
                        DimensionIDE.ID_DIMENSION_IDE = Convert.ToInt32(dr["ID_DIMENSION_IDE"]);
                        DimensionIDE.DESCRIPCION_DIMENSION = dr["DESCRIPCION"].ToString();                        
                        DimensionIDE.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return DimensionIDE;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_dimension(T_MAE_DIMENSION_IDE o_Dimension)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_inserta_dimension", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Dimension.DESCRIPCION_DIMENSION).ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Dimension.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Dimension.FEC_REG;                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_actualiza_dimension(T_MAE_DIMENSION_IDE o_Dimension)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_actualiza_dimension", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Dimension_IDE", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Dimension.XID_DIMENSION_IDE.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Dimension.DESCRIPCION_DIMENSION).ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Dimension.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Dimension.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Dimension.FLG_ESTADO).ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public List<T_MAE_DIMENSION_IDE> prd_lista_dimension_ide()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_lista_dimension_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_DIMENSION_IDE> DimensionIDE = new List<T_MAE_DIMENSION_IDE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_DIMENSION_IDE o_DimensionIDE = new T_MAE_DIMENSION_IDE();
                        o_DimensionIDE.ID_DIMENSION_IDE = Convert.ToInt32(dr["ID_DIMENSION_IDE"]);
                        o_DimensionIDE.XID_DIMENSION_IDE = CShrapEncryption.EncryptString(dr["ID_DIMENSION_IDE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_DimensionIDE.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);                        
                        DimensionIDE.Add(o_DimensionIDE);
                    }

                    cn.Close();
                    return DimensionIDE;
                }
            }
        }

    }
}
