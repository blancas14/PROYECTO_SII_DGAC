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
    public class T_MAE_MOTIVO_VUELO_AUT_DA : BaseConexion
    {
        /// <summary>
        /// Pagina los tipo de motivos de un permiso de vuelo
        /// </summary>
        /// <param name="DESCRIPCION"></param>
        /// <param name="NumPag"></param>
        /// <param name="CantRegxPagina"></param>
        /// <returns></returns>
        public List<T_MAE_MOTIVO_VUELO_AUT> PRD_SEL_PAG_MOTIVO_AUT(string cbxAmbito, string cbxAutorizacion, string DESCRIPCION, int NumPag, int CantRegxPagina)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_SEL_PAG_MOTIVO_AUT",cn))
                {
                    int _cbx_ambito = 0;
                    int _cbx_autorizacion = 0;
                    if (DataUtil.NullString(cbxAmbito).Length > 0) _cbx_ambito = Convert.ToInt32(CShrapEncryption.DecryptString(cbxAmbito.Trim(), VariablesWeb.AuthKey));
                    if (DataUtil.NullString(cbxAutorizacion).Length > 0) _cbx_autorizacion = Convert.ToInt32(CShrapEncryption.DecryptString(cbxAutorizacion.Trim(), VariablesWeb.AuthKey));

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = _cbx_ambito;
                    cmd.Parameters.Add("In_Id_Autorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = _cbx_autorizacion;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(DESCRIPCION);
                    cmd.Parameters.Add("Out_Cur_Sel_Pag_Motivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPagina;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32,32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MOTIVO_VUELO_AUT> l_MAE_MOTIVO_VUELO_AUT = new List<T_MAE_MOTIVO_VUELO_AUT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MOTIVO_VUELO_AUT o_T_MAE_MOTIVO_VUELO_AUT = new T_MAE_MOTIVO_VUELO_AUT();
                        o_T_MAE_MOTIVO_VUELO_AUT.XID_MOTIVO_VUELO_AUT = CShrapEncryption.EncryptString(dr["ID_MOTIVO_VUELO_AUT"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_MOTIVO_VUELO_AUT.XID_PERMISO_AMBITO = CShrapEncryption.EncryptString(dr["ID_PERMISO_AMBITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_MOTIVO_VUELO_AUT.DESC_AUTORIZACION = DataUtil.NullString(dr["DESCRIPCION"]);
                        o_T_MAE_MOTIVO_VUELO_AUT.DESC_ESP_MOTIVO = DataUtil.NullString(dr["DESC_ESP_MOTIVO"]);
                        o_T_MAE_MOTIVO_VUELO_AUT.DESC_ENG_MOTIVO = DataUtil.NullString(dr["DESC_ENG_MOTIVO"]);
                        o_T_MAE_MOTIVO_VUELO_AUT.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_MOTIVO_VUELO_AUT.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString().Trim());
                        l_MAE_MOTIVO_VUELO_AUT.Add(o_T_MAE_MOTIVO_VUELO_AUT);
                    }

                    cn.Close();
                    return l_MAE_MOTIVO_VUELO_AUT;

                }
            }
        }

        /// <summary>
        /// Muestra el detalle de un motivo de vuelo
        /// </summary>
        /// <param name="o_MAE_MOTIVO_VUELO_AUT"></param>
        /// <returns></returns>
        public T_MAE_MOTIVO_VUELO_AUT PRD_MSELEC_MOTIVO_VUELO_AUT (T_MAE_MOTIVO_VUELO_AUT  o_MAE_MOTIVO_VUELO_AUT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_MSELEC_MOTIVO_VUELO_AUT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Motivo_Vuelo_Aut", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_MOTIVO_VUELO_AUT.XID_MOTIVO_VUELO_AUT.Trim().Length == 0 ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_MAE_MOTIVO_VUELO_AUT.XID_MOTIVO_VUELO_AUT, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Motivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_MOTIVO_VUELO_AUT obj_TMAE_MOTIVO_VUELO_AUT = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_MOTIVO_VUELO_AUT = new T_MAE_MOTIVO_VUELO_AUT();
                        obj_TMAE_MOTIVO_VUELO_AUT.ID_MOTIVO_VUELO_AUT = 0;
                        obj_TMAE_MOTIVO_VUELO_AUT.XID_MOTIVO_VUELO_AUT = CShrapEncryption.EncryptString(dr["ID_MOTIVO_VUELO_AUT"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_MOTIVO_VUELO_AUT.XID_TIPO_AMBITO = CShrapEncryption.EncryptString(dr["ID_TIPO_AMBITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_MOTIVO_VUELO_AUT.XID_TIPO_AUTORIZACION = CShrapEncryption.EncryptString(dr["ID_TIPO_AUTORIZACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_MOTIVO_VUELO_AUT.DESC_ESP_MOTIVO = dr["DESC_ESP_MOTIVO"].ToString().Trim();
                        obj_TMAE_MOTIVO_VUELO_AUT.DESC_ENG_MOTIVO = dr["DESC_ENG_MOTIVO"].ToString().Trim();
                        obj_TMAE_MOTIVO_VUELO_AUT.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_MOTIVO_VUELO_AUT;


                }
            }
        }

        /// <summary>
        /// Registrar/Actualizar un motivo de vuelo
        /// </summary>
        /// <param name="o_MAE_MOTIVO_VUELO_AUT"></param>
        /// <returns></returns>
        public Dictionary<string, object> PRD_INSERT_MOTIVO_VUELO_AUT(T_MAE_MOTIVO_VUELO_AUT o_MAE_MOTIVO_VUELO_AUT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_INSERT_MOTIVO_VUELO_AUT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("In_Id_Tipo_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NullString(o_MAE_MOTIVO_VUELO_AUT.XID_TIPO_AMBITO).Length == 0 ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_MAE_MOTIVO_VUELO_AUT.XID_TIPO_AMBITO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Autorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NullString(o_MAE_MOTIVO_VUELO_AUT.XID_TIPO_AUTORIZACION).Length == 0 ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_MAE_MOTIVO_VUELO_AUT.XID_TIPO_AUTORIZACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Motivo_Vuelo_Aut", OracleDbType.Int32,ParameterDirection.Input).Value= DataUtil.NullString(o_MAE_MOTIVO_VUELO_AUT.XID_MOTIVO_VUELO_AUT).Length==0?0:Convert.ToInt32(CShrapEncryption.DecryptString(o_MAE_MOTIVO_VUELO_AUT.XID_MOTIVO_VUELO_AUT, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Desc_Esp_Motivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_MAE_MOTIVO_VUELO_AUT.DESC_ESP_MOTIVO) ;
                    cmd.Parameters.Add("In_Desc_Eng_Motivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_MAE_MOTIVO_VUELO_AUT.DESC_ENG_MOTIVO);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_MAE_MOTIVO_VUELO_AUT.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Flg_Activo", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_MAE_MOTIVO_VUELO_AUT.FLG_ACTIVO).ToString();
                    cmd.Parameters.Add("In_Id_Usario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_MOTIVO_VUELO_AUT.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_MOTIVO_VUELO_AUT.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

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


    }
}
