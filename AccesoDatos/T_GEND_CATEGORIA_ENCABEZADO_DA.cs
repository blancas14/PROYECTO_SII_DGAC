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
    public class T_GEND_CATEGORIA_ENCABEZADO_DA : BaseConexion
    {
        public List<T_GEND_CATEGORIA_ENCABEZADO> prd_Search_Categoria_Encabezado(T_GEND_CATEGORIA_ENCABEZADO p_Gend_Categoria_Encabezado, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BALOTARIO_PVE.PRD_SEARCH_CAT_ENCABEZADO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Encabezado_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Gend_Categoria_Encabezado.XID_ENCABEZADO_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Cod_Categoria", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Gend_Categoria_Encabezado.COD_CATEGORIA;
                    cmd.Parameters.Add("In_Desc_Categoria", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Gend_Categoria_Encabezado.DESC_CATEGORIA;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Gend_Categoria_Encabezado.FLG_ESTADO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Categoria_Encabezado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_CATEGORIA_ENCABEZADO> l_Gend_Categoria_Encabezado = new List<T_GEND_CATEGORIA_ENCABEZADO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_CATEGORIA_ENCABEZADO o_Gend_Categoria_Encabezado = new T_GEND_CATEGORIA_ENCABEZADO();
                        o_Gend_Categoria_Encabezado.XID_CATEGORIA_ENCABEZADO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CATEGORIA_ENCABEZADO"]), VariablesWeb.AuthKey);
                        o_Gend_Categoria_Encabezado.COD_CATEGORIA = DataUtil.ObjectToString(dr["COD_CATEGORIA"]);
                        o_Gend_Categoria_Encabezado.DESC_CATEGORIA = DataUtil.ObjectToString(dr["DESC_CATEGORIA"]);
                        o_Gend_Categoria_Encabezado.FLG_IMAGEN_FIGURA = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_IMAGEN_FIGURA"]));
                        o_Gend_Categoria_Encabezado.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Gend_Categoria_Encabezado.XFECHA_PUBLICACION = DataUtil.ObjectToString(dr["FECHA_PUBLICACION"]);
                        o_Gend_Categoria_Encabezado.DESC_ENCABEZADO = DataUtil.ObjectToString(dr["DESC_ENCABEZADO"]);
                        o_Gend_Categoria_Encabezado.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[7].Value));
                        l_Gend_Categoria_Encabezado.Add(o_Gend_Categoria_Encabezado);
                    }

                    cn.Close();

                    return l_Gend_Categoria_Encabezado;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Categoria_Encabezado(T_GEND_CATEGORIA_ENCABEZADO o_Gend_Categoria_Encabezado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BALOTARIO_PVE.PRD_INSERT_CAT_ENCABEZADO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Categoria_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Categoria_Encabezado.XID_CATEGORIA_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Encabezado_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Categoria_Encabezado.XID_ENCABEZADO_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Url_Imagen_Figura", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Categoria_Encabezado.URL_IMAGEN_FIGURA;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Categoria_Encabezado.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Categoria_Encabezado.FEC_REG;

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

        public T_GEND_CATEGORIA_ENCABEZADO prd_Get_Categoria_Encabezado(string XID_CATEGORIA_ENCABEZADO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BALOTARIO_PVE.PRD_GET_CATEGORIA_ENCABEZADO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Categoria_Encabezado", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_CATEGORIA_ENCABEZADO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Categoria_Encabezado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_CATEGORIA_ENCABEZADO o_Gend_Categoria_Encabezado = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Gend_Categoria_Encabezado = new T_GEND_CATEGORIA_ENCABEZADO();
                        o_Gend_Categoria_Encabezado.XID_CATEGORIA_ENCABEZADO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CATEGORIA_ENCABEZADO"]), VariablesWeb.AuthKey);
                        o_Gend_Categoria_Encabezado.XID_CATEGORIA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CATEGORIA_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Categoria_Encabezado.XID_ENCABEZADO_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ENCABEZADO_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Categoria_Encabezado.URL_IMAGEN_FIGURA = DataUtil.ObjectToString(dr["URL_IMAGEN_FIGURA"]);
                        o_Gend_Categoria_Encabezado.FLG_IMAGEN_FIGURA = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_IMAGEN_FIGURA"]));
                        o_Gend_Categoria_Encabezado.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Gend_Categoria_Encabezado.COD_CATEGORIA = DataUtil.ObjectToString(dr["COD_CATEGORIA"]);
                        o_Gend_Categoria_Encabezado.DESC_CATEGORIA = DataUtil.ObjectToString(dr["DESC_CATEGORIA"]);
                    }

                    cn.Close();

                    return o_Gend_Categoria_Encabezado;
                }
            }
        }

        public Dictionary<string, object> prd_Update_Categoria_Encabezado(T_GEND_CATEGORIA_ENCABEZADO o_Gend_Categoria_Encabezado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BALOTARIO_PVE.PRD_UPDATE_CAT_ENCABEZADO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Categoria_Encabezado", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Categoria_Encabezado.XID_CATEGORIA_ENCABEZADO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Encabezado_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Categoria_Encabezado.XID_ENCABEZADO_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Url_Imagen_Figura", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Categoria_Encabezado.URL_IMAGEN_FIGURA;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Gend_Categoria_Encabezado.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Categoria_Encabezado.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Categoria_Encabezado.FEC_ACT;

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

        public Dictionary<string, object> prd_Delete_Categoria_Encabezado(T_GEND_CATEGORIA_ENCABEZADO o_Gend_Categoria_Encabezado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BALOTARIO_PVE.PRD_DELETE_CAT_ENCABEZADO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Categoria_Encabezado", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Categoria_Encabezado.XID_CATEGORIA_ENCABEZADO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Categoria_Encabezado.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Categoria_Encabezado.FEC_ACT;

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

        public List<T_MAE_CATEGORIA_PVE> prd_Select_Categoria_Encabezado_Disponible()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BALOTARIO_PVE.PRD_SELECT_CAT_ENC_DISPONIBLE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Categoria_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CATEGORIA_PVE> l_Genm_Categoria_Pve = new List<T_MAE_CATEGORIA_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CATEGORIA_PVE o_Genm_Categoria_Pve = new T_MAE_CATEGORIA_PVE();
                        o_Genm_Categoria_Pve.XID_CATEGORIA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CATEGORIA_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Categoria_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Genm_Categoria_Pve.Add(o_Genm_Categoria_Pve);
                    }

                    cn.Close();

                    return l_Genm_Categoria_Pve;
                }
            }
        }
    }
}
