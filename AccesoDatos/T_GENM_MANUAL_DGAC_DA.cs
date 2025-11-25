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
    public class T_GENM_MANUAL_DGAC_DA : BaseConexion
    {
        public List<T_GENM_MANUAL_DGAC> prd_listar_manual()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MANUAL_DGAC.prd_listar_manual", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_MANUAL_DGAC> l_Genm_Manual = new List<T_GENM_MANUAL_DGAC>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_MANUAL_DGAC o_Genm_Aula = new T_GENM_MANUAL_DGAC();
                        o_Genm_Aula.ID_MANUAL_DGAC = DataUtil.ObjectToIntTryParse(dr["ID_MANUAL_DGAC"]);
                        o_Genm_Aula.XID_MANUAL_DGAC = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_MANUAL_DGAC"]), VariablesWeb.AuthKey);
                        o_Genm_Aula.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Genm_Aula.ARCHIVO = DataUtil.ObjectToStringTryParse(dr["ARCHIVO"]);
                        o_Genm_Aula.ID_CARPETA_ORIGEN = DataUtil.ObjectToIntTryParse(dr["ID_CARPETA_ORIGEN"]);
                        o_Genm_Aula.FLG_DIRECTORIO = DataUtil.ObjectToIntTryParse(dr["FLG_DIRECTORIO"]);
                        o_Genm_Aula.ORDEN = DataUtil.ObjectToIntTryParse(dr["ORDEN"]);
                        l_Genm_Manual.Add(o_Genm_Aula);
                    }

                    cn.Close();

                    return l_Genm_Manual;
                }
            }
        }

        public T_GENM_MANUAL_DGAC prd_get_manual(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MANUAL_DGAC.prd_get_manual", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Manual", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_MANUAL_DGAC o_Genm_Aula = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Aula = new T_GENM_MANUAL_DGAC();
                        o_Genm_Aula.ID_MANUAL_DGAC = DataUtil.ObjectToIntTryParse(dr["ID_MANUAL_DGAC"]);
                        o_Genm_Aula.XID_MANUAL_DGAC = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_MANUAL_DGAC"]), VariablesWeb.AuthKey);
                        o_Genm_Aula.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Genm_Aula.ARCHIVO = DataUtil.ObjectToStringTryParse(dr["ARCHIVO"]);                        
                    }

                    cn.Close();

                    return o_Genm_Aula;
                }
            }
        }

    }
}
