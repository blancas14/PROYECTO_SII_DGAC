using AccesoDatos.Base;
using Entidades.Helpers;
using Entidades;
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
    public class T_AUX_CONFIGURACION_CERTI_OFI_DA : BaseConexion
    {
        public List<T_AUX_CONFIGURACION_CERTI_OFI> prd_search_configuracion_certi_ofi(int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACION_OFICIALES.PRD_SEARCH_CONFIG_CERTI_OFI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Config_Certi_Ofi", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_AUX_CONFIGURACION_CERTI_OFI> lAuxConfiguracionCertiOfi = new List<T_AUX_CONFIGURACION_CERTI_OFI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_AUX_CONFIGURACION_CERTI_OFI oAuxConfiguracionCertiOfi = new T_AUX_CONFIGURACION_CERTI_OFI();
                        oAuxConfiguracionCertiOfi.XID_CONFIGURACION_CERTI_OFI = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CONFIGURACION_CERTI_OFI"]), VariablesWeb.AuthKey);
                        oAuxConfiguracionCertiOfi.NOMBRE = DataUtil.ObjectToString(dr["NOMBRE"]);
                        oAuxConfiguracionCertiOfi.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oAuxConfiguracionCertiOfi.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        oAuxConfiguracionCertiOfi.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[3].Value));
                        lAuxConfiguracionCertiOfi.Add(oAuxConfiguracionCertiOfi);
                    }

                    cn.Close();

                    return lAuxConfiguracionCertiOfi;
                }
            }
        }

        public T_AUX_CONFIGURACION_CERTI_OFI prd_get_configuracion_certi_ofi(string XID_CONFIGURACION_CERTI_OFI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACION_OFICIALES.PRD_GET_CONFIG_CERTI_OFI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Configuracion_Certi_Ofi", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_CONFIGURACION_CERTI_OFI, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Config_Certi_Ofi", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_AUX_CONFIGURACION_CERTI_OFI oAuxConfiguracionCertiOfi = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        oAuxConfiguracionCertiOfi = new T_AUX_CONFIGURACION_CERTI_OFI();
                        oAuxConfiguracionCertiOfi.XID_CONFIGURACION_CERTI_OFI = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CONFIGURACION_CERTI_OFI"]), VariablesWeb.AuthKey);
                        oAuxConfiguracionCertiOfi.NOMBRE = DataUtil.ObjectToString(dr["NOMBRE"]);
                        oAuxConfiguracionCertiOfi.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oAuxConfiguracionCertiOfi.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return oAuxConfiguracionCertiOfi;
                }
            }
        }

        public Dictionary<string, object> prd_update_configuracion_certi_ofi(T_AUX_CONFIGURACION_CERTI_OFI pAuxConfiguracionCertiOfi)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACION_OFICIALES.PRD_UPDATE_CONFIG_CERTI_OFI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Config_Certi_Ofi", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(pAuxConfiguracionCertiOfi.XID_CONFIGURACION_CERTI_OFI, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = pAuxConfiguracionCertiOfi.DESCRIPCION;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = pAuxConfiguracionCertiOfi.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = pAuxConfiguracionCertiOfi.FEC_ACT;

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

        public List<T_AUX_CONFIGURACION_CERTI_OFI> prd_select_configuracion_certi_ofi()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACION_OFICIALES.PRD_SELECT_CONFIG_CERTI_OFI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Config_Certi_Ofi", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_AUX_CONFIGURACION_CERTI_OFI> lAuxConfiguracionCertiOfi = new List<T_AUX_CONFIGURACION_CERTI_OFI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_AUX_CONFIGURACION_CERTI_OFI oAuxConfiguracionCertiOfi = new T_AUX_CONFIGURACION_CERTI_OFI();
                        oAuxConfiguracionCertiOfi.ID_CONFIGURACION_CERTI_OFI = DataUtil.ObjectToInt32(dr["ID_CONFIGURACION_CERTI_OFI"]);
                        oAuxConfiguracionCertiOfi.NOMBRE = DataUtil.ObjectToString(dr["NOMBRE"]);
                        oAuxConfiguracionCertiOfi.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oAuxConfiguracionCertiOfi.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        lAuxConfiguracionCertiOfi.Add(oAuxConfiguracionCertiOfi);
                    }

                    cn.Close();

                    return lAuxConfiguracionCertiOfi;
                }
            }
        }
    }
}
