using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_INTER_RATING_PVE_DA: BaseConexion
    {
        public T_GENM_INTER_RATING_PVE prd_Get_Inter_Rating_Pve(string XID_INTER_RATING_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_GET_INTER_RATING_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inter_Rating_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_INTER_RATING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Inter_Rating_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Dim_Inter_Rating", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_INTER_RATING_PVE o_Genm_Inter_Rating_Pve = null;
                    List<T_GEND_DIM_INTER_RATING> l_Gend_Dim_Inter_Rating = new List<T_GEND_DIM_INTER_RATING>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_DIM_INTER_RATING o_Gend_Dim_Inter_Rating = new T_GEND_DIM_INTER_RATING();
                        o_Gend_Dim_Inter_Rating.XID_DIM_INTER_RATING = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_INTER_RATING"]), VariablesWeb.AuthKey);
                        o_Gend_Dim_Inter_Rating.XID_INTER_RATING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INTER_RATING_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Dim_Inter_Rating.XID_DIM_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Dim_Inter_Rating.DESC_DIM_EVALUACION_PVE = DataUtil.ObjectToString(dr["DESC_DIM_EVALUACION_PVE"]);
                        o_Gend_Dim_Inter_Rating.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Dim_Inter_Rating.Add(o_Gend_Dim_Inter_Rating);
                    }

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Inter_Rating_Pve = new T_GENM_INTER_RATING_PVE();
                        o_Genm_Inter_Rating_Pve.XID_INTER_RATING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INTER_RATING_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Inter_Rating_Pve.XID_ESTRUCTURA_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Inter_Rating_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Genm_Inter_Rating_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Inter_Rating_Pve.XIDS_DIM_EVALUACION_PVE = l_Gend_Dim_Inter_Rating.Select(o => o.XID_DIM_EVALUACION_PVE).ToList();
                    }

                    cn.Close();

                    return o_Genm_Inter_Rating_Pve;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Inter_Rating_Pve(T_GENM_INTER_RATING_PVE o_Genm_Inter_Rating_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_INSERT_INTER_RATING_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inter_Rating_Pve", OracleDbType.Int32, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Estructura_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inter_Rating_Pve.XID_ESTRUCTURA_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Inter_Rating_Pve.DESCRIPCION;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inter_Rating_Pve.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inter_Rating_Pve.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));
                    result.Add("XID_INTER_RATING_PVE", CShrapEncryption.EncryptStringReturnNull(DataUtil.ObjectToString(cmd.Parameters[2].Value), VariablesWeb.AuthKey));

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_Update_Inter_Rating_Pve(T_GENM_INTER_RATING_PVE o_Genm_Inter_Rating_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_UPDATE_INTER_RATING_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Inter_Rating_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inter_Rating_Pve.XID_INTER_RATING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estructura_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inter_Rating_Pve.XID_ESTRUCTURA_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Xml_Dim_Evaluacion_Pve", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(o_Genm_Inter_Rating_Pve.XIDS_DIM_EVALUACION_PVE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inter_Rating_Pve.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inter_Rating_Pve.FEC_ACT;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));

                    return result;
                }
            }
        }
    }
}
