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
    public class T_GENM_AERONAVE_RAI_DA : BaseConexion
    {
        public List<T_GENM_AERONAVE_RAI> prd_lista_datos_aero_lic(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_lista_datos_aero_lic", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Datos_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_AERONAVE_RAI> l_Dato_Basico = new List<T_GENM_AERONAVE_RAI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_AERONAVE_RAI o_Datos_Basico = new T_GENM_AERONAVE_RAI();
                        o_Datos_Basico.o_T_GENM_LICENCIA_RAI = new T_GENM_LICENCIA_RAI();

                        o_Datos_Basico.XID_AERONAVE_RAI = CShrapEncryption.EncryptString(dr["ID_AERONAVE_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Datos_Basico.ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(dr["ID_AERONAVE_PA"]);
                        o_Datos_Basico.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Datos_Basico.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        o_Datos_Basico.NRO_VUELO = DataUtil.ObjectToStringTryParse(dr["NRO_VUELO"]);
                        o_Datos_Basico.XID_MODELO_PA = DataUtil.NullString(dr["ID_MODELO_PA"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Datos_Basico.DESC_MODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                        o_Datos_Basico.NRO_SERIE = DataUtil.ObjectToStringTryParse(dr["NRO_SERIE"]);
                        o_Datos_Basico.ID_AERODROMO_ORIGEN = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO_ORIGEN"]);
                        o_Datos_Basico.ID_AERODROMO_DESTINO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO_DESTINO"]);
                        o_Datos_Basico.XID_FABRICANTE_PA = DataUtil.NullString(dr["ID_FABRICANTE_PA"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Datos_Basico.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                        o_Datos_Basico.DESC_EMPRESA = DataUtil.ObjectToStringTryParse(dr["DESC_EMPRESA"]);
                        o_Datos_Basico.FLG_MATRICULA_DGAC = Convert.ToBoolean(Convert.ToInt16(dr["FLG_MATRICULA_DGAC"].ToString().Trim()));
                        o_Datos_Basico.FLG_ORIGEN = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ORIGEN"].ToString().Trim()));
                        o_Datos_Basico.DESC_ORIGEN = DataUtil.ObjectToStringTryParse(dr["DESC_ORIGEN"]);
                        o_Datos_Basico.FLG_DESTINO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DESTINO"].ToString().Trim()));
                        o_Datos_Basico.DESC_DESTINO = DataUtil.ObjectToStringTryParse(dr["DESC_DESTINO"]);
                        o_Datos_Basico.RUTA = DataUtil.ObjectToStringTryParse(dr["RUTA"]);
                        o_Datos_Basico.NRO_PASAJERO = DataUtil.ObjectToIntTryParse(dr["NRO_PASAJERO"]);
                        o_Datos_Basico.XID_LICENCIA_RAI = DataUtil.NullString(dr["ID_LICENCIA_RAI"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_LICENCIA_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Datos_Basico.ID_LICENCIA = DataUtil.ObjectToIntTryParse(dr["ID_LICENCIA"]);
                        o_Datos_Basico.ID_PERSONAL_AERONAUTICO = DataUtil.ObjectToIntTryParse(dr["ID_PERSONAL_AERONAUTICO"]);
                        o_Datos_Basico.ID_TIPO_LICENCIA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LICENCIA"]);
                        o_Datos_Basico.DESC_TIPO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_LICENCIA"]);
                        o_Datos_Basico.NRO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["NRO_LICENCIA"]);
                        o_Datos_Basico.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_COMPLETO"]);
                        o_Datos_Basico.NOMBRES = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        o_Datos_Basico.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]);
                        o_Datos_Basico.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]);
                        l_Dato_Basico.Add(o_Datos_Basico);
                    }

                    cn.Close();
                    return l_Dato_Basico;
                }
            }
        }

        public List<T_GENM_AERONAVE_RAI> prd_lista_rai_aero_lic(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_lista_rai_aero_lic", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Reporte_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_AERONAVE_RAI> l_Dato_Basico = new List<T_GENM_AERONAVE_RAI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_AERONAVE_RAI o_Datos_Basico = new T_GENM_AERONAVE_RAI();
                        o_Datos_Basico.o_T_GENM_LICENCIA_RAI = new T_GENM_LICENCIA_RAI();

                        o_Datos_Basico.ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(dr["ID_AERONAVE_PA"]);
                        o_Datos_Basico.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Datos_Basico.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        o_Datos_Basico.NRO_VUELO = DataUtil.ObjectToStringTryParse(dr["NRO_VUELO"]);
                        o_Datos_Basico.XID_MODELO_PA = DataUtil.NullString(dr["ID_MODELO_PA"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Datos_Basico.DESC_MODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                        o_Datos_Basico.NRO_SERIE = DataUtil.ObjectToStringTryParse(dr["NRO_SERIE"]);
                        o_Datos_Basico.ID_AERODROMO_ORIGEN = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO_ORIGEN"]);
                        o_Datos_Basico.ID_AERODROMO_DESTINO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO_DESTINO"]);
                        o_Datos_Basico.XID_FABRICANTE_PA = DataUtil.NullString(dr["ID_FABRICANTE_PA"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Datos_Basico.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                        o_Datos_Basico.DESC_EMPRESA = DataUtil.ObjectToStringTryParse(dr["DESC_EMPRESA"]);
                        o_Datos_Basico.FLG_MATRICULA_DGAC = Convert.ToBoolean(Convert.ToInt16(dr["FLG_MATRICULA_DGAC"].ToString().Trim()));
                        o_Datos_Basico.FLG_ORIGEN = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ORIGEN"].ToString().Trim()));
                        o_Datos_Basico.DESC_ORIGEN = DataUtil.ObjectToStringTryParse(dr["DESC_ORIGEN"]);
                        o_Datos_Basico.FLG_DESTINO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DESTINO"].ToString().Trim()));
                        o_Datos_Basico.DESC_DESTINO = DataUtil.ObjectToStringTryParse(dr["DESC_DESTINO"]);
                        o_Datos_Basico.RUTA = DataUtil.ObjectToStringTryParse(dr["RUTA"]);
                        o_Datos_Basico.NRO_PASAJERO = DataUtil.ObjectToIntTryParse(dr["NRO_PASAJERO"]);
                        /*o_Datos_Basico.XID_LICENCIA_RAI = DataUtil.NullString(dr["ID_LICENCIA_RAI"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_LICENCIA_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Datos_Basico.ID_LICENCIA = DataUtil.ObjectToIntTryParse(dr["ID_LICENCIA"]);
                        o_Datos_Basico.ID_PERSONAL_AERONAUTICO = DataUtil.ObjectToIntTryParse(dr["ID_PERSONAL_AERONAUTICO"]);
                        o_Datos_Basico.ID_TIPO_LICENCIA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LICENCIA"]);
                        o_Datos_Basico.DESC_TIPO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_LICENCIA"]);
                        o_Datos_Basico.NRO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["NRO_LICENCIA"]);*/
                        o_Datos_Basico.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(dr["PILOTO_MANDO"]);
                        /*o_Datos_Basico.NOMBRES = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        o_Datos_Basico.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]);
                        o_Datos_Basico.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]);*/
                        l_Dato_Basico.Add(o_Datos_Basico);
                    }

                    cn.Close();
                    return l_Dato_Basico;
                }
            }
        }

    }
}
