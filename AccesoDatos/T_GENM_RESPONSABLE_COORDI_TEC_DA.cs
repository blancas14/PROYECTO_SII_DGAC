using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_RESPONSABLE_COORDI_TEC_DA : BaseConexion
    {
        public List<T_GENM_RESPONSABLE_COORDI_TEC> PRD_LISTA_JEFATURA_DGAC(int ID_DIRECCION_MTC_RRHH, int ID_COORDINACION_TECNICA_RRHH)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_LISTA_JEFATURA_DGAC", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    //cmd.Parameters.Add("In_Id_DireccionCoordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_DIRECCION_COORDINACION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Direccion_MTC_RRHH", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(ID_DIRECCION_MTC_RRHH);
                    cmd.Parameters.Add("In_Id_Coordi_Tecnica_RRHH", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(ID_COORDINACION_TECNICA_RRHH);
                    cmd.Parameters.Add("Out_Cur_Jefatura", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RESPONSABLE_COORDI_TEC> l_GENM_RESPONSABLE_COORDI_TEC = new List<T_GENM_RESPONSABLE_COORDI_TEC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    DirectoryEntry DomainUser = new DirectoryEntry();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RESPONSABLE_COORDI_TEC o_T_GENM_RESPONSABLE_COORDI_TEC = new T_GENM_RESPONSABLE_COORDI_TEC();
                        o_T_GENM_RESPONSABLE_COORDI_TEC.XID_TRABAJADOR = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_RESPONSABLE_COORDI_TEC.FULL_NAME_TRABAJADOR = DataUtil.NullString(dr["FUL_NAME"]);
                        o_T_GENM_RESPONSABLE_COORDI_TEC.CONDICION_JEFATURA = DataUtil.NullString(dr["JEFATURA"]);
                        o_T_GENM_RESPONSABLE_COORDI_TEC.FLG_JEFATURA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SITUACION"]));
                        o_T_GENM_RESPONSABLE_COORDI_TEC.LOGIN = DataUtil.NullString(dr["LOGIN"]);

                        DomainUser = ValidDirectory.UserEntry(o_T_GENM_RESPONSABLE_COORDI_TEC.LOGIN);

                        if (DataUtil.NullString(DomainUser).Trim().Equals(string.Empty))
                        {
                            o_T_GENM_RESPONSABLE_COORDI_TEC.ARCHIVO_FOTO = System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString();
                        }
                        else
                        {
                            o_T_GENM_RESPONSABLE_COORDI_TEC.ARCHIVO_FOTO = DomainUser.Properties.Contains("thumbnailPhoto") == false ? System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString() : Convert.ToBase64String(DomainUser.Properties["thumbnailPhoto"][0] as byte[]) ?? String.Empty;
                        }

                        l_GENM_RESPONSABLE_COORDI_TEC.Add(o_T_GENM_RESPONSABLE_COORDI_TEC);
                    }

                    cn.Close();
                    return l_GENM_RESPONSABLE_COORDI_TEC;
                }
            }
        }
    }
}
