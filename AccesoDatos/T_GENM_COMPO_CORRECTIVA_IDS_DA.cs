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
    public class T_GENM_COMPO_CORRECTIVA_IDS_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_comp_correct_ids(T_GENM_COMPO_CORRECTIVA_IDS o_T_GENM_COMPO_CORRECTIVA_IDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_inserta_comp_correct_ids", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_COMPO_CORRECTIVA_IDS.XID_AERONAVE_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_COMPO_CORRECTIVA_IDS.NOMBRE.Trim().ToUpper();
                    cmd.Parameters.Add("In_Numero_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_COMPO_CORRECTIVA_IDS.NUMERO_SERIE.Trim().ToUpper();
                    cmd.Parameters.Add("In_Numero_Parte", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_COMPO_CORRECTIVA_IDS.NUMERO_PARTE.Trim().ToUpper();
                    cmd.Parameters.Add("In_TSN_Hora", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_COMPO_CORRECTIVA_IDS.TSN_HORA);
                    cmd.Parameters.Add("In_TSN_Minuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_COMPO_CORRECTIVA_IDS.TSN_MINUTO);
                    cmd.Parameters.Add("In_TSO_Hora", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_COMPO_CORRECTIVA_IDS.TSO_HORA);
                    cmd.Parameters.Add("In_TSO_Minuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_COMPO_CORRECTIVA_IDS.TSO_MINUTO);
                    cmd.Parameters.Add("In_Fabricante", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_COMPO_CORRECTIVA_IDS.FABRICANTE.Trim().ToUpper();
                    cmd.Parameters.Add("In_Modelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_COMPO_CORRECTIVA_IDS.MODELO.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Componente_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_COMPO_CORRECTIVA_IDS.XID_COMPONENTE_PARTE_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_COMPO_CORRECTIVA_IDS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_COMPO_CORRECTIVA_IDS.FEC_REG;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GENM_COMPO_CORRECTIVA_IDS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[14].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[15].Value.ToString().Trim());
                    return result;

                }
            }
        }

        public List<T_GENM_COMPO_CORRECTIVA_IDS> prd_sel_comp_correctiva_ids(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_sel_comp_correctiva_ids", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Comp_Correct_IDS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_COMPO_CORRECTIVA_IDS> l_Genm_Comp_Correctiva = new List<T_GENM_COMPO_CORRECTIVA_IDS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_COMPO_CORRECTIVA_IDS o_Genm_Comp_Correctiva = new T_GENM_COMPO_CORRECTIVA_IDS();
                        o_Genm_Comp_Correctiva.XID_COMPO_CORRECTIVA_IDS = CShrapEncryption.EncryptString(dr["ID_COMPO_CORRECTIVA_IDS"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Comp_Correctiva.XID_AERONAVE_IDS = CShrapEncryption.EncryptString(dr["ID_AERONAVE_IDS"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Comp_Correctiva.XID_COMPONENTE_PARTE_IDS = CShrapEncryption.EncryptString(dr["ID_COMPONENTE_PARTE_IDS"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Comp_Correctiva.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString();
                        o_Genm_Comp_Correctiva.NUMERO_PARTE = dr["NUMERO_PARTE"].ToString();
                        o_Genm_Comp_Correctiva.NOMBRE = dr["NOMBRE"].ToString();
                        o_Genm_Comp_Correctiva.FABRICANTE = dr["FABRICANTE"].ToString();
                        o_Genm_Comp_Correctiva.MODELO = dr["MODELO"].ToString();
                        o_Genm_Comp_Correctiva.TSN_HORA = Convert.ToInt32(dr["TSN_HORA"].ToString());
                        o_Genm_Comp_Correctiva.TSN_MINUTO = Convert.ToInt32(dr["TSN_MINUTO"].ToString());
                        o_Genm_Comp_Correctiva.TSO_HORA = Convert.ToInt32(dr["TSO_HORA"].ToString());
                        o_Genm_Comp_Correctiva.TSO_MINUTO = Convert.ToInt32(dr["TSO_MINUTO"].ToString());
                        l_Genm_Comp_Correctiva.Add(o_Genm_Comp_Correctiva);
                    }

                    cn.Close();
                    return l_Genm_Comp_Correctiva;
                }
            }
        }

        public Dictionary<string, object> prd_update_comp_correct_ids(T_GENM_COMPO_CORRECTIVA_IDS o_T_GENM_COMPO_CORRECTIVA_IDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_update_comp_correct_ids", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Compo_Correc_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_COMPO_CORRECTIVA_IDS.XID_COMPO_CORRECTIVA_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Aeronave_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_COMPO_CORRECTIVA_IDS.XID_AERONAVE_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_COMPO_CORRECTIVA_IDS.NOMBRE.Trim().ToUpper();
                    cmd.Parameters.Add("In_Numero_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_COMPO_CORRECTIVA_IDS.NUMERO_SERIE.Trim().ToUpper();
                    cmd.Parameters.Add("In_Numero_Parte", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_COMPO_CORRECTIVA_IDS.NUMERO_PARTE.Trim().ToUpper();
                    cmd.Parameters.Add("In_TSN_Hora", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_COMPO_CORRECTIVA_IDS.TSN_HORA);
                    cmd.Parameters.Add("In_TSN_Minuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_COMPO_CORRECTIVA_IDS.TSN_MINUTO);
                    cmd.Parameters.Add("In_TSO_Hora", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_COMPO_CORRECTIVA_IDS.TSO_HORA);
                    cmd.Parameters.Add("In_TSO_Minuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_COMPO_CORRECTIVA_IDS.TSO_MINUTO);
                    cmd.Parameters.Add("In_Fabricante", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_COMPO_CORRECTIVA_IDS.FABRICANTE.Trim().ToUpper();
                    cmd.Parameters.Add("In_Modelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_COMPO_CORRECTIVA_IDS.MODELO.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Componente_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_COMPO_CORRECTIVA_IDS.XID_COMPONENTE_PARTE_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_COMPO_CORRECTIVA_IDS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_COMPO_CORRECTIVA_IDS.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GENM_COMPO_CORRECTIVA_IDS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[15].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[16].Value.ToString().Trim());
                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_delete_comp_correct_ids(T_GENM_COMPO_CORRECTIVA_IDS o_T_GENM_COMPO_CORRECTIVA_IDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_delete_comp_correct_ids", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Compo_Correc_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_COMPO_CORRECTIVA_IDS.XID_COMPO_CORRECTIVA_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_COMPO_CORRECTIVA_IDS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_COMPO_CORRECTIVA_IDS.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[4].Value.ToString().Trim());
                    return result;

                }
            }
        }


    }
}
