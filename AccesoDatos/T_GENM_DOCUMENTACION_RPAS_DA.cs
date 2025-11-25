using AccesoDatos.Base;
using Entidades;
using Oracle.DataAccess.Client;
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
    public class T_GENM_DOCUMENTACION_RPAS_DA : BaseConexion
    {
        public List<T_GENM_DOCUMENTACION_RPAS> PRD_PAGINA_DOCUMENTACION_RPAS(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_PAGINA_DOCUMENTACION_RPAS", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim();
                    cmd.Parameters.Add("Out_Cur_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DOCUMENTACION_RPAS> l_GENM_DOCUMENTACION_RPAS = new List<T_GENM_DOCUMENTACION_RPAS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DOCUMENTACION_RPAS o_GENM_DOCUMENTACION_RPAS = new T_GENM_DOCUMENTACION_RPAS();
                        o_GENM_DOCUMENTACION_RPAS.XID_DOCUMENTACION = CShrapEncryption.EncryptString(dr["ID_DOCUMENTACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_DOCUMENTACION_RPAS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_GENM_DOCUMENTACION_RPAS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GENM_DOCUMENTACION_RPAS.FLG_ACTIVO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ACTIVO"].ToString().Trim()));
                        o_GENM_DOCUMENTACION_RPAS.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GENM_DOCUMENTACION_RPAS.Add(o_GENM_DOCUMENTACION_RPAS);
                    }

                    cn.Close();
                    return l_GENM_DOCUMENTACION_RPAS;
                }
            }
        }

        public T_GENM_DOCUMENTACION_RPAS PRD_DET_DOCUMENTACION_RPAS(T_GENM_DOCUMENTACION_RPAS OBJ)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_DET_DOCUMENTACION_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(OBJ.XID_DOCUMENTACION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_DOCUMENTACION_RPAS obj_GENM_DOCUMENTACION_RPAS = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GENM_DOCUMENTACION_RPAS = new T_GENM_DOCUMENTACION_RPAS();
                        obj_GENM_DOCUMENTACION_RPAS.XID_DOCUMENTACION = CShrapEncryption.EncryptString(dr["ID_DOCUMENTACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_DOCUMENTACION_RPAS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_GENM_DOCUMENTACION_RPAS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_GENM_DOCUMENTACION_RPAS.FLG_ACTIVO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ACTIVO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_GENM_DOCUMENTACION_RPAS;

                }
            }
        }

        public Dictionary<string, object> PRD_INSERTA_DOCUMENTACION_RPAS(T_GENM_DOCUMENTACION_RPAS obj)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_INSERTA_DOCUMENTACION_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = obj.DESCRIPCION.Trim();
                    cmd.Parameters.Add("In_Flg_Activo", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(obj.FLG_ACTIVO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = obj.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = obj.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = obj.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = obj.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters["Out_Flg_Result"].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters["Out_Message"].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> PRD_ACTUALIZA_DOCUMENTACION_RPAS(T_GENM_DOCUMENTACION_RPAS obj)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_ACTUALIZA_DOCU_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(obj.XID_DOCUMENTACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = obj.DESCRIPCION.Trim();
                    cmd.Parameters.Add("In_Flg_Activo", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(obj.FLG_ACTIVO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = obj.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = obj.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters["Out_Flg_Result"].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters["Out_Message"].Value.ToString().Trim());

                    return result;

                }
            }
        }
    }
}
