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
    public class T_GEND_DIM_RATING_FORM_DA : BaseConexion
    {
        public T_GEND_DIM_RATING_FORM prd_Get_Dim_Rating_Form(string XID_DIM_RATING_FORM)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_GET_DIM_RATING_FORM", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Dim_Rating_Form", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_DIM_RATING_FORM, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Dim_Rating_Form", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Criterio_Rating_Form", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_DIM_RATING_FORM o_Gend_Dim_Rating_Form = null;
                    List<T_GEND_CRITERIO_RATING_FORM> l_Gend_Criterio_Rating_Form = new List<T_GEND_CRITERIO_RATING_FORM>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_CRITERIO_RATING_FORM o_Gend_Criterio_Rating_Form = new T_GEND_CRITERIO_RATING_FORM();
                        o_Gend_Criterio_Rating_Form.XID_CRITERIO_RATING_FORM = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CRITERIO_RATING_FORM"]), VariablesWeb.AuthKey);
                        o_Gend_Criterio_Rating_Form.XID_DIM_RATING_FORM = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_RATING_FORM"]), VariablesWeb.AuthKey);
                        o_Gend_Criterio_Rating_Form.XID_CRITERIO_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CRITERIO_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Criterio_Rating_Form.DESC_CRITERIO_EVALUACION_PVE = DataUtil.ObjectToString(dr["DESC_CRITERIO_EVALUACION_PVE"]);
                        o_Gend_Criterio_Rating_Form.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Criterio_Rating_Form.Add(o_Gend_Criterio_Rating_Form);
                    }

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Gend_Dim_Rating_Form = new T_GEND_DIM_RATING_FORM();
                        o_Gend_Dim_Rating_Form.XID_DIM_RATING_FORM = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_RATING_FORM"]), VariablesWeb.AuthKey);
                        o_Gend_Dim_Rating_Form.XID_SECCION_RATING_FORM = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_SECCION_RATING_FORM"]), VariablesWeb.AuthKey);
                        o_Gend_Dim_Rating_Form.XID_DIM_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Dim_Rating_Form.DESC_DIM_EVALUACION_PVE = DataUtil.ObjectToString(dr["DESC_DIM_EVALUACION_PVE"]);
                        o_Gend_Dim_Rating_Form.XIDS_CRITERIO_EVALUACION_PVE = l_Gend_Criterio_Rating_Form.Select(o => o.XID_CRITERIO_EVALUACION_PVE).ToList();
                        o_Gend_Dim_Rating_Form.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Gend_Dim_Rating_Form;
                }
            }
        }

        public Dictionary<string, object> prd_Update_Dim_Rating_Form(T_GEND_DIM_RATING_FORM o_Gend_Dim_Rating_Form)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_UPDATE_DIM_RATING_FORM", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Dim_Rating_Form", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Dim_Rating_Form.XID_DIM_RATING_FORM, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Xml_Dim_Evaluacion_Pve", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(o_Gend_Dim_Rating_Form.XIDS_CRITERIO_EVALUACION_PVE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Dim_Rating_Form.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Dim_Rating_Form.FEC_ACT;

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
