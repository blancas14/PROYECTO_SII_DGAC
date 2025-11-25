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
    public class T_MAE_FIESTAS_ANO_DA : BaseConexion
    {
        public List<T_MAE_FIESTAS_ANO> prd_select_fiesta_ano()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_select_fiesta_ano", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("Out_Cur_Fiestas_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_FIESTAS_ANO> lFiestas_Ano = new List<T_MAE_FIESTAS_ANO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oFiestas_Ano = new T_MAE_FIESTAS_ANO();
                        oFiestas_Ano.ID_FIESTA_ANO = Convert.ToInt32(dr["ID_FIESTA_ANO"]);
                        oFiestas_Ano.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        lFiestas_Ano.Add(oFiestas_Ano);
                    }

                    cn.Close();
                    return lFiestas_Ano;
                }
            }
        }

        public List<T_MAE_FIESTAS_ANO> prd_pagina_fiesta_ano(T_MAE_FIESTAS_ANO sFiestas_Ano)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_pagina_fiesta_ano", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Fecha_Desde", OracleDbType.Varchar2, ParameterDirection.Input).Value = sFiestas_Ano.FECHA_DESDE ?? "";
                    cmd.Parameters.Add("In_Fecha_Hasta", OracleDbType.Varchar2, ParameterDirection.Input).Value = sFiestas_Ano.FECHA_HASTA ?? "";
                    cmd.Parameters.Add("Out_Cur_Fiestas_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = sFiestas_Ano.CantRegxPag;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = sFiestas_Ano.Pagina;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_FIESTAS_ANO> lFiestas_Ano = new List<T_MAE_FIESTAS_ANO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_FIESTAS_ANO oFiestas_Ano = new T_MAE_FIESTAS_ANO();
                        oFiestas_Ano.ID_FIESTA_ANO = Convert.ToInt32(dr["ID_FIESTA_ANO"]);
                        oFiestas_Ano.FECHA = DataUtil.ObjectToDateTime(dr["FECHA"]);
                        oFiestas_Ano.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oFiestas_Ano.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        oFiestas_Ano.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString());
                        lFiestas_Ano.Add(oFiestas_Ano);
                    }

                    cn.Close();
                    return lFiestas_Ano;
                }
            }
        }

        public T_MAE_FIESTAS_ANO prd_obtener_fiesta_ano(int ID_FIESTAS_ANO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_obtener_fiesta_ano", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Fiesta_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = ID_FIESTAS_ANO;
                    cmd.Parameters.Add("Out_Cur_Fiestas_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_FIESTAS_ANO oFiestas_Ano = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        oFiestas_Ano = new T_MAE_FIESTAS_ANO();
                        oFiestas_Ano.ID_FIESTA_ANO = Convert.ToInt32(dr["ID_FIESTA_ANO"]);
                        oFiestas_Ano.FECHA = DataUtil.ObjectToDateTime(dr["FECHA"]);
                        oFiestas_Ano.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oFiestas_Ano.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return oFiestas_Ano;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_fiesta_ano(T_MAE_FIESTAS_ANO oFiestas_Ano)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_inserta_fiesta_ano", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Fecha", OracleDbType.Date, ParameterDirection.Input).Value = oFiestas_Ano.FECHA;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oFiestas_Ano.DESCRIPCION.Trim();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oFiestas_Ano.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oFiestas_Ano.FEC_REG;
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


        public Dictionary<string, object> prd_modifica_fiesta_ano(T_MAE_FIESTAS_ANO oFiestas_Ano)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_modifica_fiesta_ano", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Fiesta_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = oFiestas_Ano.ID_FIESTA_ANO;
                    cmd.Parameters.Add("In_Fecha", OracleDbType.Date, ParameterDirection.Input).Value = oFiestas_Ano.FECHA;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oFiestas_Ano.DESCRIPCION.Trim();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oFiestas_Ano.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oFiestas_Ano.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oFiestas_Ano.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString())));
                    result.Add("message", cmd.Parameters[7].Value.ToString().Trim());

                    return result;
                }
            }
        }
    }
}
