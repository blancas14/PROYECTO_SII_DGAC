using AccesoDatos.Base;
using Entidades;
using Entidades.Base;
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
    public class T_MAE_LUGAR_TRAMO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite listar el lugar/tramo*/
        public List<T_MAE_LUGAR_TRAMO> prd_select_lugar_tramo()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_lugar_tramo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Lugartramo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_LUGAR_TRAMO> l_MAE_LUGAR_TRAMO = new List<T_MAE_LUGAR_TRAMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_LUGAR_TRAMO o_TMAE_LUGAR_TRAMO = new T_MAE_LUGAR_TRAMO();
                        o_TMAE_LUGAR_TRAMO.XLUGARTRAMO = CShrapEncryption.EncryptString(dr["ID_LUGAR_TRAMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_LUGAR_TRAMO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_LUGAR_TRAMO.Add(o_TMAE_LUGAR_TRAMO);
                    }

                    cn.Close();
                    return l_MAE_LUGAR_TRAMO;
                }
            }
        }

        public List<T_MAE_LUGAR_TRAMO> prd_sel_pag_LugarTramo(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_pag_LugarTramo", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_LugarTramo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_LUGAR_TRAMO> l_MAE_LUGAR_TRAMO = new List<T_MAE_LUGAR_TRAMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_LUGAR_TRAMO o_T_MAE_LUGAR_TRAMO = new T_MAE_LUGAR_TRAMO();
                        o_T_MAE_LUGAR_TRAMO.XLUGARTRAMO = CShrapEncryption.EncryptString(dr["ID_LUGAR_TRAMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_LUGAR_TRAMO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_LUGAR_TRAMO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_LUGAR_TRAMO.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_LUGAR_TRAMO.Add(o_T_MAE_LUGAR_TRAMO);
                    }

                    cn.Close();
                    return l_MAE_LUGAR_TRAMO;
                }
            }
        }


        public T_MAE_LUGAR_TRAMO prd_det_LugarTramo(T_MAE_LUGAR_TRAMO o_MAE_LUGAR_TRAMO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_det_LugarTramo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_LugarTramo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_LUGAR_TRAMO.XLUGARTRAMO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_LugarTramo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_LUGAR_TRAMO obj_TMAE_LUGAR_TRAMO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_LUGAR_TRAMO = new T_MAE_LUGAR_TRAMO();
                        obj_TMAE_LUGAR_TRAMO.ID_LUGAR_TRAMO = 0;
                        obj_TMAE_LUGAR_TRAMO.XLUGARTRAMO = CShrapEncryption.EncryptString(dr["ID_LUGAR_TRAMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_LUGAR_TRAMO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_LUGAR_TRAMO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TMAE_LUGAR_TRAMO.FLG_EDITAR = Convert.ToBoolean(Convert.ToInt16(dr["FLG_EDITAR"].ToString().Trim()));
                        obj_TMAE_LUGAR_TRAMO.DESCRIPCION_ESTADO = dr["DESCRIPCION_ESTADO"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_TMAE_LUGAR_TRAMO;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_LugarTramo(T_MAE_LUGAR_TRAMO o_TMAE_LUGAR_TRAMO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_LugarTramo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_LUGAR_TRAMO.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_LUGAR_TRAMO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_LUGAR_TRAMO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_LUGAR_TRAMO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_LUGAR_TRAMO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_LUGAR_TRAMO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[7].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_LugarTramo(T_MAE_LUGAR_TRAMO o_TMAE_LUGAR_TRAMO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_LugarTramo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_LugarTramo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_LUGAR_TRAMO.XLUGARTRAMO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_LUGAR_TRAMO.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_LUGAR_TRAMO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_LUGAR_TRAMO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_LUGAR_TRAMO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_LUGAR_TRAMO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_LUGAR_TRAMO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());

                    return result;

                }
            }
        }
        public List<BEAutocomplete> prd_BuscaLugarTramo(string Filtro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_BuscaLugarTramo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_dato", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_LugarTramo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEAutocomplete> l_TGENM_LUGARTRAMO = new List<BEAutocomplete>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEAutocomplete o_TGENM_LUGARTRAMO = new BEAutocomplete();
                        o_TGENM_LUGARTRAMO.value = CShrapEncryption.EncryptString(dr["ID_LUGAR_TRAMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_LUGARTRAMO.label = dr["DESCRIPCION"].ToString().Trim();
                        l_TGENM_LUGARTRAMO.Add(o_TGENM_LUGARTRAMO);
                    }

                    cn.Close();
                    return l_TGENM_LUGARTRAMO;
                }
            }
        }

        





    }
}
