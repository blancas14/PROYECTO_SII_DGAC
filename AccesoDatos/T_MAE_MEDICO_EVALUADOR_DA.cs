using Entidades;
using Oracle.ManagedDataAccess.Client;
using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;
using AccesoDatos.Base;

namespace AccesoDatos
{
    public class T_MAE_MEDICO_EVALUADOR_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();
        /*Permite paginar los registros del color de cabello*/
        public List<T_MAE_MEDICO_EVALUADOR> prd_sel_pag_medico_evaluador(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_sel_pag_medico_evaluador", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_medico_evaluador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MEDICO_EVALUADOR> l_MAE_MEDICO_EVALUADOR = new List<T_MAE_MEDICO_EVALUADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MEDICO_EVALUADOR o_T_MAE_MEDICO_EVALUADOR = new T_MAE_MEDICO_EVALUADOR();
                        o_T_MAE_MEDICO_EVALUADOR.XID_MEDICO_EVALUADOR = CShrapEncryption.EncryptString(dr["ID_MEDICO_EVALUADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_MEDICO_EVALUADOR.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_MEDICO_EVALUADOR.XID_TIPO_CENTRO_MEDICO = CShrapEncryption.EncryptString(dr["ID_TIPO_CENTRO_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_MEDICO_EVALUADOR.DESCRIPCION_CENTRO_MEDICO = dr["DESCRIPCION_CENTRO_MEDICO"].ToString().Trim();
                        o_T_MAE_MEDICO_EVALUADOR.CARGO = DataUtil.ObjectToString(dr["CARGO"]);
                        o_T_MAE_MEDICO_EVALUADOR.RANGO = DataUtil.ObjectToString(dr["RANGO"]);
                        o_T_MAE_MEDICO_EVALUADOR.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_MEDICO_EVALUADOR.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());

                        o_T_MAE_MEDICO_EVALUADOR.ID_MEDICO_EVALUADOR = DataUtil.ObjectToInt32(dr["ID_MEDICO_EVALUADOR"]);
                        
                        l_MAE_MEDICO_EVALUADOR.Add(o_T_MAE_MEDICO_EVALUADOR);
                    }

                    cn.Close();
                    return l_MAE_MEDICO_EVALUADOR;
                }
            }
        }

        public T_MAE_MEDICO_EVALUADOR prd_det_medico_evaluador(T_MAE_MEDICO_EVALUADOR o_MAE_MEDICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_det_medico_evaluador", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_medico_evaluador", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_MEDICO.XID_MEDICO_EVALUADOR.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Medico_evaluador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_MEDICO_EVALUADOR obj_T_MAE_MEDICO_EVALUADOR = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_T_MAE_MEDICO_EVALUADOR = new T_MAE_MEDICO_EVALUADOR();
                        obj_T_MAE_MEDICO_EVALUADOR.ID_MEDICO_EVALUADOR = 0;
                        obj_T_MAE_MEDICO_EVALUADOR.XID_MEDICO_EVALUADOR = CShrapEncryption.EncryptString(dr["ID_MEDICO_EVALUADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_MAE_MEDICO_EVALUADOR.XID_TIPO_CENTRO_MEDICO = CShrapEncryption.EncryptString(dr["ID_TIPO_CENTRO_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_MAE_MEDICO_EVALUADOR.DESCRIPCION_CENTRO_MEDICO = dr["DESCRIPCION_CENTRO_MEDICO"].ToString().Trim();
                        obj_T_MAE_MEDICO_EVALUADOR.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_T_MAE_MEDICO_EVALUADOR.CARGO = DataUtil.ObjectToString(dr["CARGO"]);
                        obj_T_MAE_MEDICO_EVALUADOR.RANGO = DataUtil.ObjectToString(dr["RANGO"]);
                        obj_T_MAE_MEDICO_EVALUADOR.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_T_MAE_MEDICO_EVALUADOR.FLG_EDITAR = Convert.ToBoolean(Convert.ToInt16(dr["FLG_EDITAR"].ToString().Trim()));
                        obj_T_MAE_MEDICO_EVALUADOR.DESCRIPCION_ESTADO = dr["DESCRIPCION_ESTADO"].ToString().Trim();
                        obj_T_MAE_MEDICO_EVALUADOR.ARCHIVO_FOTO = dr["ID_MEDICO_EVALUADOR"].ToString().Trim() + ".jpg";
                    }

                    cn.Close();
                    return obj_T_MAE_MEDICO_EVALUADOR;

                }
            }
        }

        public List<T_MAE_MEDICO_EVALUADOR> prd_select_local_medico()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_select_local_medico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_local_Medico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MEDICO_EVALUADOR> l_MAE_MEDICO_EVALUADOR = new List<T_MAE_MEDICO_EVALUADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MEDICO_EVALUADOR o_TMAE_MEDICO_EVALUADOR = new T_MAE_MEDICO_EVALUADOR();
                        o_TMAE_MEDICO_EVALUADOR.XID_MEDICO_EVALUADOR = CShrapEncryption.EncryptString(dr["ID_MEDICO_EVALUADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_MEDICO_EVALUADOR.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_MEDICO_EVALUADOR.Add(o_TMAE_MEDICO_EVALUADOR);
                    }

                    cn.Close();
                    return l_MAE_MEDICO_EVALUADOR;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_medico_evaluador(T_MAE_MEDICO_EVALUADOR o_TMAE_MEDICO_EVALUADOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_inserta_medico_evaluador", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_MEDICO_EVALUADOR.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Id_Centro_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_MEDICO_EVALUADOR.XID_TIPO_CENTRO_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Cargo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TMAE_MEDICO_EVALUADOR.CARGO);
                    cmd.Parameters.Add("In_Rango", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TMAE_MEDICO_EVALUADOR.RANGO);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_MEDICO_EVALUADOR.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_MEDICO_EVALUADOR.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_MEDICO_EVALUADOR.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_MEDICO_EVALUADOR.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_MEDICO_EVALUADOR.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Firma", OracleDbType.Blob, ParameterDirection.Input).Value = o_TMAE_MEDICO_EVALUADOR.FIRMA;
                    cmd.Parameters.Add("Out_Id_Medico_Evaluador", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[9].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[10].Value.ToString().Trim());
                    result.Add("Id_Medico_Evaluador", cmd.Parameters[12].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_medico_evaluador(T_MAE_MEDICO_EVALUADOR o_TMAE_MEDICO_EVALUADOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_actualiza_medico_evaluador", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_medico_evaluador", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_MEDICO_EVALUADOR.XID_MEDICO_EVALUADOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Centro_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_MEDICO_EVALUADOR.XID_TIPO_CENTRO_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Cargo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TMAE_MEDICO_EVALUADOR.CARGO);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_MEDICO_EVALUADOR.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Rango", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TMAE_MEDICO_EVALUADOR.RANGO);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_MEDICO_EVALUADOR.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_MEDICO_EVALUADOR.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_MEDICO_EVALUADOR.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_MEDICO_EVALUADOR.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_MEDICO_EVALUADOR.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Firma", OracleDbType.Blob, ParameterDirection.Input).Value = o_TMAE_MEDICO_EVALUADOR.FIRMA;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[10].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[11].Value.ToString().Trim());

                    return result;

                }
            }
        }
    }
}
