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
    public class T_MAE_FORMATO_OPERACION_DA : BaseConexion
    {
        public List<T_MAE_FORMATO_OPERACION> PRD_PAG_FORMATO_OPERA_DRP(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_PAG_FORMATO_OPERA_DRP", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Tipo_Operacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_FORMATO_OPERACION> l_MAE_FORMATO_OPERACION = new List<T_MAE_FORMATO_OPERACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_FORMATO_OPERACION o_MAE_FORMATO_OPERACION = new T_MAE_FORMATO_OPERACION();
                        o_MAE_FORMATO_OPERACION.XID_FORMATO_OPERACION = CShrapEncryption.EncryptString(dr["ID_FORMATO_OPERACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_FORMATO_OPERACION.ID_FORMATO_OPERACION = DataUtil.ObjectToInt32(dr["ID_FORMATO_OPERACION"]);
                        o_MAE_FORMATO_OPERACION.DESCRIPCION = DataUtil.NullString(dr["DESCRIPCION"]);
                        //o_MAE_FORMATO_OPERACION.DESCRIPCION = DataUtil.ObjectToInt32(dr["ID_FORMATO_OPERACION"]).ToString()+".-"+ DataUtil.NullString(dr["DESCRIPCION"]);
                        o_MAE_FORMATO_OPERACION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_MAE_FORMATO_OPERACION.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_FORMATO_OPERACION.Add(o_MAE_FORMATO_OPERACION);
                    }

                    cn.Close();
                    return l_MAE_FORMATO_OPERACION;
                }
            }
        }

        public T_MAE_FORMATO_OPERACION PRD_MSELECT_FORMATO_OPERA_DRP(string XID_FORMATO_OPERACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_MSELEC_FORMATO_OPERA", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Formato", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_FORMATO_OPERACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Formato", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_MAE_FORMATO_OPERACION o_MAE_FORMATO_OPERACION = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_MAE_FORMATO_OPERACION = new T_MAE_FORMATO_OPERACION();
                        o_MAE_FORMATO_OPERACION.XID_FORMATO_OPERACION = CShrapEncryption.EncryptString(dr["ID_FORMATO_OPERACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_FORMATO_OPERACION.ID_FORMATO_OPERACION = DataUtil.ObjectToInt32(dr["ID_FORMATO_OPERACION"]);
                        o_MAE_FORMATO_OPERACION.DESCRIPCION = DataUtil.NullString(dr["DESCRIPCION"]);
                        o_MAE_FORMATO_OPERACION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_MAE_FORMATO_OPERACION.ID_TIPO_AMBITO = DataUtil.ObjectToInt32(dr["ID_TIPO_AMBITO"]);
                    }

                    cn.Close();
                    return o_MAE_FORMATO_OPERACION;
                }
            }
        }

        public List<T_MAE_FORMATO_OPERACION> prd_get_tipo_operacion(int Id_Tipo_Ambito, string Id_Ano)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AERODROMO.prd_get_tipo_operacion", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Tipo_Ambito;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ano;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_FORMATO_OPERACION> l_MAE_FORMATO_OPERACION = new List<T_MAE_FORMATO_OPERACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_FORMATO_OPERACION o_MAE_FORMATO_OPERACION = new T_MAE_FORMATO_OPERACION();                        
                        o_MAE_FORMATO_OPERACION.ID_FORMATO_OPERACION = DataUtil.ObjectToInt32(dr["ID_FORMATO_OPERACION"]);
                        o_MAE_FORMATO_OPERACION.DESCRIPCION = DataUtil.NullString(dr["DESCRIPCION"]);
                        l_MAE_FORMATO_OPERACION.Add(o_MAE_FORMATO_OPERACION);
                    }

                    cn.Close();
                    return l_MAE_FORMATO_OPERACION;
                }
            }
        }
    }
}
