using AccesoDatos.Base;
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
    public class T_GENM_ENTIDAD_FINANCIERA_DA : BaseConexion
    {
        public List<T_GENM_ENTIDAD_FINANCIERA> PRD_PAGINA_ENTIDAD_FINANZA(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_PAGINA_ENTIDAD_FINANZA", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_DescrBanco", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_EntidadFinanza", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_ENTIDAD_FINANCIERA> l_GENM_ENTIDAD_FINANCIERA = new List<T_GENM_ENTIDAD_FINANCIERA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_ENTIDAD_FINANCIERA o_T_GENM_ENTIDAD_FINANCIERA = new T_GENM_ENTIDAD_FINANCIERA();
                        o_T_GENM_ENTIDAD_FINANCIERA.XID_HPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_HPERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_ENTIDAD_FINANCIERA.RUC = dr["RUC"].ToString().Trim();
                        o_T_GENM_ENTIDAD_FINANCIERA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_T_GENM_ENTIDAD_FINANCIERA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_GENM_ENTIDAD_FINANCIERA.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GENM_ENTIDAD_FINANCIERA.Add(o_T_GENM_ENTIDAD_FINANCIERA);
                    }

                    cn.Close();
                    return l_GENM_ENTIDAD_FINANCIERA;
                }
            }
        }
    }
}
