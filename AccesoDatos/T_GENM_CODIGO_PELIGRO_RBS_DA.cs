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
    public class T_GENM_CODIGO_PELIGRO_RBS_DA : BaseConexion
    {
        public T_GENM_CODIGO_PELIGRO_RBS prd_detalle_peligro_rbs(T_GENM_CODIGO_PELIGRO_RBS o_Codigo_Peligro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VIGILANCIA_RBS.prd_detalle_peligro_rbs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Contenido_Lista_DSA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Codigo_Peligro.XID_CONTENIDO_LISTA_DSA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_CODIGO_PELIGRO_RBS obj_Datos = new T_GENM_CODIGO_PELIGRO_RBS();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Datos.XID_CODIGO_PELIGRO_RBS = CShrapEncryption.EncryptString(dr["ID_CODIGO_PELIGRO_RBS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Datos.XID_CONTENIDO_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_CONTENIDO_LISTA_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Datos.XID_PELIGRO_RBS = CShrapEncryption.EncryptString(dr["ID_PELIGRO_RBS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Datos.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        obj_Datos.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));

                    }

                    List<string> l_Estado = new List<string>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_Estado.Add(DataUtil.ObjectToStringTryParse(dr["ID_ESTADO_RBS"]));
                    }
                    obj_Datos.l_T_MAE_ESTADO_RBS_Idx = l_Estado;

                    cn.Close();
                    return obj_Datos;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_peligro_rbs(T_GENM_CODIGO_PELIGRO_RBS o_Codigo_Peligro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VIGILANCIA_RBS.prd_inserta_peligro_rbs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Codigo_Peligro.DESCRIPCION).ToUpper();
                    cmd.Parameters.Add("In_Id_Contenido_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(CShrapEncryption.DecryptString(o_Codigo_Peligro.XID_CONTENIDO_LISTA_DSA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Peligro_RBS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(CShrapEncryption.DecryptString(o_Codigo_Peligro.XID_PELIGRO_RBS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Codigo_Peligro.XID_ESTADO_RBS);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Codigo_Peligro.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Codigo_Peligro.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Codigo_Peligro.FEC_REG;
                    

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
        public Dictionary<string, object> prd_update_peligro_rbs(T_GENM_CODIGO_PELIGRO_RBS o_Codigo_Peligro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VIGILANCIA_RBS.prd_update_peligro_rbs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Codigo_Peligro", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(CShrapEncryption.DecryptString(o_Codigo_Peligro.XID_CODIGO_PELIGRO_RBS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Codigo_Peligro.DESCRIPCION).ToUpper();
                    cmd.Parameters.Add("In_Id_Contenido_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(CShrapEncryption.DecryptString(o_Codigo_Peligro.XID_CONTENIDO_LISTA_DSA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Peligro_RBS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(CShrapEncryption.DecryptString(o_Codigo_Peligro.XID_PELIGRO_RBS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Codigo_Peligro.XID_ESTADO_RBS);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Codigo_Peligro.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Codigo_Peligro.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Codigo_Peligro.FEC_ACT;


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
