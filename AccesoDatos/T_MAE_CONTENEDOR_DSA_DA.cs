using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_MAE_CONTENEDOR_DSA_DA : BaseConexion
    {
        public List<T_MAE_CONTENEDOR_DSA> prd_lista_contenedor()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_lista_contenedor", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CONTENEDOR_DSA> l_t_Mae_Contenedor = new List<T_MAE_CONTENEDOR_DSA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CONTENEDOR_DSA o_MAE_CONTENEDOR_DSA = new T_MAE_CONTENEDOR_DSA();
                        o_MAE_CONTENEDOR_DSA.ID_CONTENEDOR_DSA = Convert.ToInt32(dr["ID_CONTENEDOR_DSA"].ToString().Trim());
                        o_MAE_CONTENEDOR_DSA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_CONTENEDOR_DSA.XID_CONTENEDOR_DSA = CShrapEncryption.EncryptString(dr["ID_CONTENEDOR_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_t_Mae_Contenedor.Add(o_MAE_CONTENEDOR_DSA);
                    }

                    cn.Close();
                    return l_t_Mae_Contenedor;

                }
            }
        }

        public List<T_MAE_CONTENEDOR_DSA> prd_pag_lista_contenedor(string DESCRIPCION, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_pag_lista_contenedor", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("IN_DESCRIPCION", OracleDbType.Varchar2, ParameterDirection.Input).Value = DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CONTENEDOR_DSA> Contenedor = new List<T_MAE_CONTENEDOR_DSA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CONTENEDOR_DSA o_Contenedor = new T_MAE_CONTENEDOR_DSA();
                        o_Contenedor.ID_CONTENEDOR_DSA = Convert.ToInt32(dr["ID_CONTENEDOR_DSA"]);
                        o_Contenedor.XID_CONTENEDOR_DSA = CShrapEncryption.EncryptString(dr["ID_CONTENEDOR_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Contenedor.DESCRIPCION = Regex.Replace(DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]), @"<[^>]*>", String.Empty);
                        o_Contenedor.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_Contenedor.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
                        Contenedor.Add(o_Contenedor);
                    }

                    cn.Close();
                    return Contenedor;
                }
            }
        }

        public T_MAE_CONTENEDOR_DSA prd_detalle_contenedor(T_MAE_CONTENEDOR_DSA o_Contenedor)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_detalle_contenedor", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Contenedor", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Contenedor.XID_CONTENEDOR_DSA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Contenedor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_CONTENEDOR_DSA Contenedor = null;


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        Contenedor = new T_MAE_CONTENEDOR_DSA();
                        Contenedor.XID_CONTENEDOR_DSA = CShrapEncryption.EncryptString(dr["ID_CONTENEDOR_DSA"].ToString(), VariablesWeb.AuthKey);
                        Contenedor.ID_CONTENEDOR_DSA = Convert.ToInt32(dr["ID_CONTENEDOR_DSA"]);
                        Contenedor.DESCRIPCION_CONTENIDO = dr["DESCRIPCION"].ToString();
                        Contenedor.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return Contenedor;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_contenedor(T_MAE_CONTENEDOR_DSA o_Contenedor)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_inserta_contenedor", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Contenedor.DESCRIPCION_CONTENIDO.Trim();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Contenedor.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Contenedor.FEC_REG;
                    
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
        public Dictionary<string, object> prd_actualiza_contenedor(T_MAE_CONTENEDOR_DSA o_Contenedor)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_actualiza_contenedor", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Contenedor", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Contenedor.XID_CONTENEDOR_DSA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Contenedor.DESCRIPCION_CONTENIDO.Trim();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Contenedor.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Contenedor.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Contenedor.FLG_ESTADO).ToString();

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

    }
}
