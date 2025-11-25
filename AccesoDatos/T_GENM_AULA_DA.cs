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
    public class T_GENM_AULA_DA : BaseConexion
    {
        public T_GENM_AULA prd_get_aula_instructor()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSTRUCTOR_AVSEC.prd_get_aula_instructor", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Aula", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_AULA o_Genm_Aula = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Aula = new T_GENM_AULA();
                        o_Genm_Aula.ID_AULA = DataUtil.ObjectToIntTryParse(dr["ID_AULA"]);
                        o_Genm_Aula.XID_AULA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_AULA"]), VariablesWeb.AuthKey);
                        o_Genm_Aula.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                    }

                    cn.Close();
                    return o_Genm_Aula;
                }
            }
        }
        public List<T_GENM_AULA> prd_listar_aula()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSTRUCTOR_AVSEC.prd_listar_aula", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Aula", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_AULA> l_Genm_Aula = new List<T_GENM_AULA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_AULA o_Genm_Aula = new T_GENM_AULA();
                        o_Genm_Aula.ID_AULA = DataUtil.ObjectToIntTryParse(dr["ID_AULA"]);
                        o_Genm_Aula.XID_AULA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_AULA"]), VariablesWeb.AuthKey);
                        o_Genm_Aula.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Genm_Aula.Add(o_Genm_Aula);
                    }

                    cn.Close();

                    return l_Genm_Aula;
                }
            }
        }

    }
}
