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
    public class T_MAE_TIPO_MEDICO_DA : BaseConexion
    {
        public List<T_MAE_TIPO_MEDICO> Prd_Select_Tipo_Medico()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_SELECT_TIPO_MEDICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    cn.Close();

                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_TIPO_MEDICO> l_MAE_TIPO_MEDICO = new List<T_MAE_TIPO_MEDICO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_MEDICO o_MAE_TIPO_MEDICO = new T_MAE_TIPO_MEDICO();
                        o_MAE_TIPO_MEDICO.XID_TIPO_MEDICO = CShrapEncryption.EncryptString(dr["ID_TIPO_MEDICO"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_MEDICO.DESCRIPCION = DataUtil.NullString(dr["DESCRIPCION"]);
                        o_MAE_TIPO_MEDICO.ABREVIATURA = DataUtil.NullString(dr["ABREVIATURA"]);
                        l_MAE_TIPO_MEDICO.Add(o_MAE_TIPO_MEDICO);
                    }

                    return l_MAE_TIPO_MEDICO;
                }
            }
        }
    }
}
