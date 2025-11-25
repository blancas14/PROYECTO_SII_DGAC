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
    public class T_GENM_DATOS_BASICO_NO_DA : BaseConexion
    {
        public List<T_GENM_DATOS_BASICO_NO> prd_lista_datos_basico(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_lista_datos_basico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DATOS_BASICO_NO> l_Dato_Basico = new List<T_GENM_DATOS_BASICO_NO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DATOS_BASICO_NO o_Datos_Basico = new T_GENM_DATOS_BASICO_NO();
                        o_Datos_Basico.XID_DATOS_BASICO_NO = CShrapEncryption.EncryptString(dr["ID_DATOS_BASICO_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Datos_Basico.XID_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Datos_Basico.ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(dr["ID_AERONAVE_PA"]);
                        o_Datos_Basico.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        o_Datos_Basico.XID_MODELO_PA = DataUtil.NullString(dr["ID_MODELO_PA"]).Trim().Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Datos_Basico.DESC_MODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                        o_Datos_Basico.NRO_SERIE = DataUtil.ObjectToStringTryParse(dr["NRO_SERIE"]);
                        o_Datos_Basico.ID_AERODROMO_ORIGEN = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO_ORIGEN"]);
                        o_Datos_Basico.ID_AERODROMO_DESTINO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO_DESTINO"]);
                        o_Datos_Basico.RUMBO = DataUtil.ObjectToStringTryParse(dr["RUMBO"]);
                        o_Datos_Basico.VELOCIDAD = DataUtil.ObjectToDecimalTryParse(dr["VELOCIDAD"]);
                        o_Datos_Basico.NIVEL_VUELO_ALTITUD = DataUtil.ObjectToIntTryParse(dr["NIVEL_VUELO_ALTITUD"]); //Convert.ToDecimal(dr["NIVEL_VUELO_ALTITUD"].ToString().Trim());
                        o_Datos_Basico.IAS = DataUtil.ObjectToStringTryParse(dr["IAS"]);
                        o_Datos_Basico.FLG_EDTOPS = Convert.ToBoolean(Convert.ToInt16(dr["FLG_EDTOPS"].ToString().Trim()));
                        o_Datos_Basico.FIR = DataUtil.ObjectToStringTryParse(dr["FIR"]);
                        o_Datos_Basico.DESC_AERODROMO_ORIGEN = DataUtil.ObjectToStringTryParse(dr["DESC_AERODROMO_ORIGEN"]);
                        o_Datos_Basico.DESC_AERODROMO_DESTINO = DataUtil.ObjectToStringTryParse(dr["DESC_AERODROMO_DESTINO"]);
                        o_Datos_Basico.DESC_FASE_VUELO = DataUtil.ObjectToStringTryParse(dr["DESC_FASE_VUELO"]);
                        o_Datos_Basico.XID_FASE_VUELO = CShrapEncryption.EncryptString(dr["ID_FASE_VUELO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Datos_Basico.ID_FABRICANTE_PA = DataUtil.ObjectToIntTryParse(dr["ID_FABRICANTE_PA"]);
                        o_Datos_Basico.XID_FABRICANTE_PA = DataUtil.NullString(dr["ID_FABRICANTE_PA"]).Trim().Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Datos_Basico.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                        o_Datos_Basico.DESC_EMPRESA = DataUtil.ObjectToStringTryParse(dr["DESC_ADMINISTRADOR"]);
                        o_Datos_Basico.FLG_MATRICULA_DGAC = Convert.ToBoolean(Convert.ToInt16(dr["FLG_MATRICULA_DGAC"]));
                        l_Dato_Basico.Add(o_Datos_Basico);
                    }

                    cn.Close();
                    return l_Dato_Basico;
                }
            }
        }
    }
}
