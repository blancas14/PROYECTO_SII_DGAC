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
    public class T_MAE_TIPO_ADJUNTO_AUT_DA : BaseConexion
    {
        //PAGINA TIPO DE ADJUNTO
        public List<T_MAE_TIPO_ADJUNTO_AUT> PRD_SEL_PAG_TIPO_ADJUNTO_AUT(string DESCRIPCION, int NumPag, int CantRegxPag)
        {
            using(OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_SEL_PAG_TIPO_ADJUNTO_AUT", cn))
                {
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DESCRIPCION.Trim();
                    cmd.Parameters.Add("Out_Cur_Sel_Pag_Tip_Adj", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 8).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_ADJUNTO_AUT> l_MAE_TIPO_ADJUNTO_AUT = new List<T_MAE_TIPO_ADJUNTO_AUT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_ADJUNTO_AUT o_TMAE_TIPO_ADJUNTO_AUT = new T_MAE_TIPO_ADJUNTO_AUT();
                        o_TMAE_TIPO_ADJUNTO_AUT.XID_TIPO_ADJUNTO_AUT = CShrapEncryption.EncryptString(dr["ID_TIPO_ADJUNTO_AUT"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_ADJUNTO_AUT.DESC_ADJUNTO_ESP = dr["DESC_ADJUNTO_ESP"].ToString().Trim();
                        o_TMAE_TIPO_ADJUNTO_AUT.DESC_ADJUNTO_ENG = dr["DESC_ADJUNTO_ENG"].ToString().Trim();
                        o_TMAE_TIPO_ADJUNTO_AUT.FLG_ACTIVO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ACTIVO"].ToString().Trim())); ;
                        o_TMAE_TIPO_ADJUNTO_AUT.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_TIPO_ADJUNTO_AUT.Add(o_TMAE_TIPO_ADJUNTO_AUT);
                    }

                    cn.Close();

                    return l_MAE_TIPO_ADJUNTO_AUT;
                }
            }
        }

        //INSERTAR TIPO DE ADJUNTO
        public Dictionary<string, object> PRD_INSERT_TIPO_ADJUNTO_AUT (T_MAE_TIPO_ADJUNTO_AUT o_tipo_audjunto)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_INSERT_TIPO_ADJUNTO_AUT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Adjunto_Aut", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_tipo_audjunto.XID_TIPO_ADJUNTO_AUT, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Desc_Adjunto_Esp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_tipo_audjunto.DESC_ADJUNTO_ESP);
                    cmd.Parameters.Add("In_Desc_Adjunto_Eng", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_tipo_audjunto.DESC_ADJUNTO_ENG);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = "1";
                    cmd.Parameters.Add("In_Flg_Activo", OracleDbType.Char, ParameterDirection.Input).Value = "1";
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_tipo_audjunto.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_tipo_audjunto.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_tipo_audjunto.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_tipo_audjunto.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 200).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 200).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[9].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[10].Value.ToString().Trim());


                    return result;
                }
            }
        }

        public T_MAE_TIPO_ADJUNTO_AUT PRD_MSELECT_TIPO_ADJ_AUT(T_MAE_TIPO_ADJUNTO_AUT obj_TipoAdjunto)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_MSELECT_TIPO_ADJ_AUT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Adjunto_Aut", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(obj_TipoAdjunto.XID_TIPO_ADJUNTO_AUT, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tipo_Adjunto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    obj_TipoAdjunto = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TipoAdjunto = new T_MAE_TIPO_ADJUNTO_AUT();
                        obj_TipoAdjunto.XID_TIPO_ADJUNTO_AUT = CShrapEncryption.EncryptString(dr["ID_TIPO_ADJUNTO_AUT"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TipoAdjunto.DESC_ADJUNTO_ESP = dr["DESC_ADJUNTO_ESP"].ToString().Trim();
                        obj_TipoAdjunto.DESC_ADJUNTO_ENG = dr["DESC_ADJUNTO_ENG"].ToString().Trim();
                        obj_TipoAdjunto.FLG_ACTIVO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ACTIVO"].ToString().Trim())); ;
                    }

                    cn.Close();

                    return obj_TipoAdjunto;
                }
            }
        }

        
    }
}
