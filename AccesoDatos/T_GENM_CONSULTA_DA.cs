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
using UtilFactoria;
using UtilFactoria.MyExtensions;

namespace AccesoDatos
{
    public class T_GENM_CONSULTA_DA : BaseConexion
    {
        public string prd_select_global_name()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("SELECT * FROM GLOBAL_NAME", cn))
                {
                    cmd.BindByName = true;
                    cmd.Parameters.Clear();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    string GLOBAL_NAME = String.Empty;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        GLOBAL_NAME = DataUtil.ObjectToString(dr["GLOBAL_NAME"]);
                    }

                    cn.Close();

                    return GLOBAL_NAME;
                }
            }
        }

        public List<string> prd_select_object_type()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("SELECT DISTINCT OBJECT_TYPE FROM USER_OBJECTS ORDER BY OBJECT_TYPE", cn))
                {
                    cmd.BindByName = true;
                    cmd.Parameters.Clear();
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<string> lStr = new List<string>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        lStr.Add(DataUtil.ObjectToString(dr["OBJECT_TYPE"]));
                    }

                    cn.Close();

                    return lStr;
                }
            }
        }

        public List<T_GENM_USER_OBJECT> prd_search_user_object(string OBJECT_TYPE, string OBJECT_NAME)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("SELECT * FROM USER_OBJECTS WHERE OBJECT_TYPE = :In_Object_Type AND UPPER(OBJECT_NAME) LIKE '%' || UPPER(:In_Object_Name) || '%' ORDER BY OBJECT_NAME", cn))
                {
                    cmd.BindByName = true;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Object_Type", OracleDbType.Varchar2, ParameterDirection.Input).Value = OBJECT_TYPE;
                    cmd.Parameters.Add("In_Object_Name", OracleDbType.Varchar2, ParameterDirection.Input).Value = OBJECT_NAME;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_USER_OBJECT> lGenmUserObject = new List<T_GENM_USER_OBJECT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_USER_OBJECT oGenmUserObject = new T_GENM_USER_OBJECT();
                        oGenmUserObject.OBJECT_TYPE = DataUtil.ObjectToString(dr["OBJECT_TYPE"]);
                        oGenmUserObject.OBJECT_NAME = DataUtil.ObjectToString(dr["OBJECT_NAME"]);
                        lGenmUserObject.Add(oGenmUserObject);
                    }

                    cn.Close();

                    return lGenmUserObject;
                }
            }
        }

        public DataTable prd_get_resultado_consulta(string CONSULTA, bool FLG_CONSULTA_COMPLETA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                try
                {
                    if (CONSULTA.Contains("INSERT ", StringComparison.OrdinalIgnoreCase) ||
                        CONSULTA.Contains("UPDATE ", StringComparison.OrdinalIgnoreCase) ||
                        CONSULTA.Contains("DELETE ", StringComparison.OrdinalIgnoreCase))
                    {
                        using (OracleCommand cmd = new OracleCommand(CONSULTA, cn))
                        {
                            cmd.BindByName = true;
                            cmd.CommandType = CommandType.Text;
                            cmd.Parameters.Clear();

                            cn.Open();
                            int res = cmd.ExecuteNonQuery();
                            OracleDataAdapter da = new OracleDataAdapter(cmd);

                            cn.Close();

                            DataTable data = new DataTable();
                            data.Columns.Add("RESULTADO");

                            DataRow dr = data.NewRow();
                            dr["RESULTADO"] = string.Format("{0} filas afectadas", res);
                            data.Rows.Add(dr);

                            return data;
                        }
                    }
                    else
                    {
                        using (OracleCommand cmd = new OracleCommand(CONSULTA, cn))
                        {
                            cmd.BindByName = true;
                            cmd.CommandType = CommandType.Text;
                            cmd.Parameters.Clear();

                            cn.Open();

                            cmd.ExecuteNonQuery();
                            OracleDataAdapter da = new OracleDataAdapter(cmd);

                            DataSet ds = new DataSet();
                            da.Fill(ds);

                            cn.Close();

                            if (!FLG_CONSULTA_COMPLETA && ds.Tables[0].Rows.Count > 21000)
                            {
                                throw new Exception("La consulta ha excedido el límite máximo de 21000 filas. Utiliza la opción de descarga Excel.");
                            }

                            return ds.Tables[0];
                        }
                    }
                }
                catch (Exception ex)
                {
                    DataTable data = new DataTable();
                    data.Columns.Add("ERROR");

                    DataRow dr = data.NewRow();
                    dr["ERROR"] = ex.Message.ToString();
                    data.Rows.Add(dr);

                    return data;
                }
            }
        }

        public DataTable prd_search_column_object(string OBJECT_NAME)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("SELECT * FROM ALL_TAB_COLUMNS WHERE TABLE_NAME = :In_Object_Name ORDER BY COLUMN_ID", cn))
                {
                    cmd.BindByName = true;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Object_Name", OracleDbType.Varchar2, ParameterDirection.Input).Value = OBJECT_NAME;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    cn.Close();

                    return ds.Tables[0];
                }
            }
        }

        public DataTable prd_get_script_object(string OBJECT_NAME, string OBJECT_TYPE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("SELECT DBMS_METADATA.GET_DDL(:In_Object_Type, :In_Object_Name) AS SCRIPT FROM DUAL", cn))
                {
                    cmd.BindByName = true;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Object_Name", OracleDbType.Varchar2, ParameterDirection.Input).Value = OBJECT_NAME;
                    cmd.Parameters.Add("In_Object_Type", OracleDbType.Varchar2, ParameterDirection.Input).Value = OBJECT_TYPE.Replace(" ", "_"); ;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    cn.Close();

                    return ds.Tables[0];
                }
            }
        }

        public DataTable prd_search_data_object(string OBJECT_NAME, int PAGE_NUMBER, int PAGE_SIZE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                var cmdText = @"WITH CTE AS (
                    SELECT A.*, 
                    COUNT(*) OVER () AS TOTAL_COUNT, 
                    ROW_NUMBER() OVER (ORDER BY ID_USUARIO) AS RNUM 
                    FROM " + OBJECT_NAME + @" A
                )
                SELECT *
                FROM CTE
                WHERE RNUM BETWEEN " + ((PAGE_NUMBER - 1) * PAGE_SIZE + 1) + " AND " + (PAGE_NUMBER * PAGE_SIZE);

                using (OracleCommand cmd = new OracleCommand(cmdText, cn))
                {
                    cmd.BindByName = true;
                    cmd.Parameters.Clear();
                    //cmd.Parameters.Add("In_Posicion", OracleDbType.Int32, ParameterDirection.Input).Value = posicion;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    cn.Close();

                    return ds.Tables[0];
                }
            }
        }

        public DataTable prd_data_dictionary_object(string OBJECT_NAME)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                var cmdText = @"SELECT
                    ATC.OWNER AS SCHEMA_NM, 
                    ATC.TABLE_NAME AS TABLE_NM, 
                    ATC.COLUMN_ID AS ORD_POS, 
                    ATC.COLUMN_NAME AS COLUMN_NM, 
                    (COALESCE(ATC.DATA_TYPE, 'UNKNOWN') ||
                        DECODE(ATC.DATA_TYPE,
                        'NUMBER',
                        DECODE(ATC.DATA_PRECISION, NULL, '', '(' || TO_CHAR(ATC.DATA_PRECISION) || DECODE(ATC.DATA_SCALE,NULL,'',0,'',',' || TO_CHAR(ATC.DATA_SCALE) ) || ')' ),
                        'FLOAT', '(' || TO_CHAR(ATC.DATA_PRECISION) || ')',
                        'VARCHAR2', '(' || TO_CHAR(ATC.DATA_LENGTH) || ')',
                        'NVARCHAR2', '(' || TO_CHAR(ATC.DATA_LENGTH) || ')',
                        'VARCHAR', '(' || TO_CHAR(ATC.DATA_LENGTH) || ')',
                        'CHAR', '(' || TO_CHAR(ATC.DATA_LENGTH) || ')',
                        'RAW', '(' || TO_CHAR(ATC.DATA_LENGTH) || ')',
                        'MLSLABEL',DECODE(ATC.DATA_LENGTH,NULL,'',0,'','(' || TO_CHAR(ATC.DATA_LENGTH) || ')'),
                        '')
                    ) AS DATA_TYP, 
                    CASE WHEN ATC.NULLABLE = 'Y' THEN 'NULL' ELSE 'NOT NULL' END AS NULLABLE, 
                    DCC.COMMENTS AS DESCRIPTION
                FROM ALL_TAB_COLUMNS  ATC
                INNER JOIN ALL_COL_COMMENTS DCC ON ATC.OWNER = DCC.OWNER AND ATC.TABLE_NAME = DCC.TABLE_NAME AND ATC.COLUMN_NAME = DCC.COLUMN_NAME
                WHERE ATC.OWNER = 'SII_DGAC'
                AND ATC.TABLE_NAME = :In_Object_Name ORDER BY ATC.COLUMN_ID";

                using (OracleCommand cmd = new OracleCommand(cmdText, cn))
                {
                    cmd.BindByName = true;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Object_Name", OracleDbType.Varchar2, ParameterDirection.Input).Value = OBJECT_NAME;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    cn.Close();

                    return ds.Tables[0];
                }
            }
        }
    }
}
