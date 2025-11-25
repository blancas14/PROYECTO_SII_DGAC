using AccesoDatos.Base;
using Entidades;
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
    public class T_MAE_TIPO_EXAMEN_MEDICO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite Listar la nacionalidad para mostrarlo en la tabla*/
        public List<T_MAE_TIPO_EXAMEN_MEDICO> prd_sel_pag_tipo_examen_medico(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_sel_pag_tipo_examen_medico", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Examen_Medico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_EXAMEN_MEDICO> l_MAE_TIPO_EXAMEN_MEDICO = new List<T_MAE_TIPO_EXAMEN_MEDICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_EXAMEN_MEDICO o_TMAE_TIPO_EXAMEN_MEDICO = new T_MAE_TIPO_EXAMEN_MEDICO();
                        o_TMAE_TIPO_EXAMEN_MEDICO.XID_TIPO_EXAMEN_MEDICO = CShrapEncryption.EncryptString(dr["ID_TIPO_EXAMEN_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_EXAMEN_MEDICO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_TIPO_EXAMEN_MEDICO.ABREVIATURA = dr["ABREVIATURA"].ToString().Trim();
                        o_TMAE_TIPO_EXAMEN_MEDICO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_TIPO_EXAMEN_MEDICO.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_TIPO_EXAMEN_MEDICO.Add(o_TMAE_TIPO_EXAMEN_MEDICO);
                    }

                    cn.Close();
                    return l_MAE_TIPO_EXAMEN_MEDICO;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_tip_examen_medico(T_MAE_TIPO_EXAMEN_MEDICO o_TMAE_TIPO_EXAMEN_MEDICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_inserta_tip_examen_medico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_EXAMEN_MEDICO.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Abreviatura", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_EXAMEN_MEDICO.ABREVIATURA.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_EXAMEN_MEDICO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_EXAMEN_MEDICO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_EXAMEN_MEDICO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_EXAMEN_MEDICO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_EXAMEN_MEDICO.FEC_ACT;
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

        public T_MAE_TIPO_EXAMEN_MEDICO prd_det_Tipo_Examen_Medico(T_MAE_TIPO_EXAMEN_MEDICO o_TMAE_TIPO_EXAMEN_MEDICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_det_Tipo_Examen_Medico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Examen", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_EXAMEN_MEDICO.XID_TIPO_EXAMEN_MEDICO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tipo_Examen", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_EXAMEN_MEDICO obj_TMAE_TIPO_EXAMEN_MEDICO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_TIPO_EXAMEN_MEDICO = new T_MAE_TIPO_EXAMEN_MEDICO();
                        obj_TMAE_TIPO_EXAMEN_MEDICO.ID_TIPO_EXAMEN_MEDICO = 0;
                        obj_TMAE_TIPO_EXAMEN_MEDICO.XID_TIPO_EXAMEN_MEDICO = CShrapEncryption.EncryptString(dr["ID_TIPO_EXAMEN_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_EXAMEN_MEDICO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_TIPO_EXAMEN_MEDICO.ABREVIATURA = dr["ABREVIATURA"].ToString().Trim();
                        obj_TMAE_TIPO_EXAMEN_MEDICO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TMAE_TIPO_EXAMEN_MEDICO.FLG_EDITAR = Convert.ToBoolean(Convert.ToInt16(dr["FLG_EDITAR"].ToString().Trim()));
                        obj_TMAE_TIPO_EXAMEN_MEDICO.DESCRIPCION_ESTADO = dr["DESCRIPCION_ESTADO"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_TMAE_TIPO_EXAMEN_MEDICO;

                }
            }
        }

        public Dictionary<string, object> prd_act_tip_examen_medico(T_MAE_TIPO_EXAMEN_MEDICO o_TMAE_TIPO_EXAMEN_MEDICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_act_tip_examen_medico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Examen_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_EXAMEN_MEDICO.XID_TIPO_EXAMEN_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_EXAMEN_MEDICO.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Abreviatura", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_EXAMEN_MEDICO.ABREVIATURA.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_EXAMEN_MEDICO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_EXAMEN_MEDICO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_EXAMEN_MEDICO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_EXAMEN_MEDICO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_EXAMEN_MEDICO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());

                    return result;

                }
            }
        }

    }
}
