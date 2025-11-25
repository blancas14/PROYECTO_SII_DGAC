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
    public class T_GENM_PERSONA_PARENTESCO_DA : BaseConexion
    {
        public List<T_GENM_PERSONA_PARENTESCO> PRD_PAGINA_FAMILIAR_PN (string XID_PERSONA_NATURAL , string XID_TRABAJADOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_PAGINA_FAMILIAR_PN", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_PERSONA_NATURAL,VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_trabajador", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Familiar", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_PARENTESCO> L_GENM_PERSONA_PARENTESCO = new List<T_GENM_PERSONA_PARENTESCO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_PARENTESCO o_GENM_PERSONA_PARENTESCO = new T_GENM_PERSONA_PARENTESCO();
                        o_GENM_PERSONA_PARENTESCO.XID_PERSONA_PARENTESCO = CShrapEncryption.EncryptString(dr["ID_PERSONA_PARENTESCO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PERSONA_PARENTESCO.XID_TIPO_PARENTESCO = CShrapEncryption.EncryptString(dr["ID_TIPO_PARENTESCO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PERSONA_PARENTESCO.XID_CONOCIDO_PARENTESCO = CShrapEncryption.EncryptString(dr["ID_CONOCIDO_PARENTESCO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PERSONA_PARENTESCO.XPERSONANATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PERSONA_PARENTESCO.XID_TRABAJADOR = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PERSONA_PARENTESCO.APE_PATERNO = DataUtil.NullString(dr["APE_PATERNO"]);
                        o_GENM_PERSONA_PARENTESCO.APE_MATERNO = DataUtil.NullString(dr["APE_MATERNO"]);
                        o_GENM_PERSONA_PARENTESCO.NOMBRE = DataUtil.NullString(dr["NOMBRE"]);
                        o_GENM_PERSONA_PARENTESCO.DESC_PARENTESCO = DataUtil.NullString(dr["DESC_PARENTESCO"]);
                        o_GENM_PERSONA_PARENTESCO.DESC_GENERO = DataUtil.NullString(dr["DESC_GENERO"]);
                        o_GENM_PERSONA_PARENTESCO.STR_FEC_NACIMIENTO = DataUtil.NullString(dr["FECHA_NACIMIENTO"]);

                        o_GENM_PERSONA_PARENTESCO.FLG_RESPONSABLE = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RESPONSABLE"]));

                        L_GENM_PERSONA_PARENTESCO.Add(o_GENM_PERSONA_PARENTESCO);
                    }

                    cn.Close();

                    return L_GENM_PERSONA_PARENTESCO;
                }   
            }
        }


        public T_GENM_PERSONA_NATURAL PRD_MSELECT_FAMILIAR_PN(string XID_PERSONA_PARENTESCO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_MSELECT_FAMILIAR_PN", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Parentesco", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_PERSONA_PARENTESCO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Familiar", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PERSONA_NATURAL o_GENM_PERSONA_PARENTESCO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        o_GENM_PERSONA_PARENTESCO = new T_GENM_PERSONA_NATURAL();
                        o_GENM_PERSONA_PARENTESCO.XID_PERSONA_PARENTESCO = CShrapEncryption.EncryptString(dr["ID_PERSONA_PARENTESCO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PERSONA_PARENTESCO.XID_TIPO_PARENTESCO = CShrapEncryption.EncryptString(dr["ID_TIPO_PARENTESCO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PERSONA_PARENTESCO.XID_CONOCIDO_PARENTESCO = CShrapEncryption.EncryptString(dr["ID_CONOCIDO_PARENTESCO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PERSONA_PARENTESCO.XPERSONANATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PERSONA_PARENTESCO.XID_TRABAJADOR = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PERSONA_PARENTESCO.APELLIDO_PATERNO = DataUtil.NullString(dr["APELLIDO_PATERNO"]);
                        o_GENM_PERSONA_PARENTESCO.APELLIDO_MATERNO = DataUtil.NullString(dr["APELLIDO_MATERNO"]);
                        o_GENM_PERSONA_PARENTESCO.NOMBRE = DataUtil.NullString(dr["NOMBRES"]);

                        o_GENM_PERSONA_PARENTESCO.XID_TIPO_DOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PERSONA_PARENTESCO.NUMERO_DOCUMENTO = DataUtil.NullString(dr["NUMERO_DOCUMENTO"]);
                        o_GENM_PERSONA_PARENTESCO.XTIPOGENERO = CShrapEncryption.EncryptString(dr["ID_TIPO_GENERO"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_GENM_PERSONA_PARENTESCO.XTIPOESTADOCIVIL = CShrapEncryption.EncryptString(dr["ID_TIPO_ESTADO_CIVIL"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_GENM_PERSONA_PARENTESCO.TELEFONO = DataUtil.NullString(dr["TELEFONO"]);
                        o_GENM_PERSONA_PARENTESCO.TELEFONO_ADICIONAL = DataUtil.NullString(dr["TELEFONO_ADICIONAL"]);
                        o_GENM_PERSONA_PARENTESCO.CORREO = DataUtil.NullString(dr["CORREO"]);

                        o_GENM_PERSONA_PARENTESCO.DIRECCION = DataUtil.NullString(dr["DIRECCION"]);
                        o_GENM_PERSONA_PARENTESCO.DIRECCION_RENIEC = DataUtil.NullString(dr["DESC_DIRECCION_RENIEC"]);
                        o_GENM_PERSONA_PARENTESCO.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PERSONA_PARENTESCO.XID_NACIONALIDAD = CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_GENM_PERSONA_PARENTESCO.FECHA_NACIMIENTO = DataUtil.NullString(dr["FECHA_NACIMIENTO"]);
                        o_GENM_PERSONA_PARENTESCO.XID_NACIONALIDAD = CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PERSONA_PARENTESCO.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PERSONA_PARENTESCO.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PERSONA_PARENTESCO.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_GENM_PERSONA_PARENTESCO.FLG_RESPONSABLE = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RESPONSABLE"]));
                    }

                    cn.Close();

                    return o_GENM_PERSONA_PARENTESCO;
                }
            }
        }



    }
}
