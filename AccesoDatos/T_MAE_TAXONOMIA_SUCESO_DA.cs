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
    public class T_MAE_TAXONOMIA_SUCESO_DA : BaseConexion
    {
        public List<T_MAE_TAXONOMIA_SUCESO> prd_select_taxonomia_suceso()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_SELECT_TAXONOMIA_SUCESO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Taxonomia_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TAXONOMIA_SUCESO> lMaeTaxonomiaSuceso = new List<T_MAE_TAXONOMIA_SUCESO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TAXONOMIA_SUCESO oMaeTaxonomiaSuceso = new T_MAE_TAXONOMIA_SUCESO();
                        oMaeTaxonomiaSuceso.XID_TAXONOMIA_SUCESO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TAXONOMIA_SUCESO"]), VariablesWeb.AuthKey);
                        oMaeTaxonomiaSuceso.CODIGO = DataUtil.ObjectToString(dr["CODIGO"]);
                        oMaeTaxonomiaSuceso.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oMaeTaxonomiaSuceso.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        lMaeTaxonomiaSuceso.Add(oMaeTaxonomiaSuceso);
                    }

                    cn.Close();

                    return lMaeTaxonomiaSuceso;
                }
            }
        }

        public List<T_MAE_TAXONOMIA_SUCESO> prd_get_grupo_adrep(int Id_Persona_Juridica, int Id_Ano)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_get_grupo_adrep", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Ano;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TAXONOMIA_SUCESO> lMaeTaxonomiaSuceso = new List<T_MAE_TAXONOMIA_SUCESO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TAXONOMIA_SUCESO oMaeTaxonomiaSuceso = new T_MAE_TAXONOMIA_SUCESO();
                        oMaeTaxonomiaSuceso.XID_TAXONOMIA_SUCESO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TAXONOMIA_SUCESO"]), VariablesWeb.AuthKey);
                        oMaeTaxonomiaSuceso.ID_TAXONOMIA_SUCESO = DataUtil.ObjectToIntTryParse(dr["ID_TAXONOMIA_SUCESO"]);
                        oMaeTaxonomiaSuceso.CODIGO = DataUtil.ObjectToStringTryParse(dr["CODIGO"]);
                        oMaeTaxonomiaSuceso.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        oMaeTaxonomiaSuceso.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_COMPLETO"]);
                        lMaeTaxonomiaSuceso.Add(oMaeTaxonomiaSuceso);
                    }

                    cn.Close();

                    return lMaeTaxonomiaSuceso;
                }
            }
        }

    }
}
