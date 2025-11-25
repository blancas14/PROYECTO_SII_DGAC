using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Helpers
{
    public class ListtoDataTableConverter
    {
        public DataTable ToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);
            
            var properties = typeof(T)
                .GetProperties()
                .Where(pi => pi.GetCustomAttributes(typeof(DataColumnAttribute), false).Any())
                .ToList();

            var attributes = properties
                .Select(pi => new { property = pi, attribute = pi.GetCustomAttributes(typeof(DataColumnAttribute), true).First() as DataColumnAttribute })
                .OrderBy(rc => rc.attribute.Order)
                .ToList();
            
            foreach (var attr in attributes)
            {
                dataTable.Columns.Add(attr.attribute.Title);
            }
            foreach (T item in items)
            {
                var values = new object[attributes.Count];
                for (int i = 0; i < attributes.Count; i++)
                {
                    if (attributes[i].property.PropertyType == typeof(bool))
                    {
                        values[i] = (bool)attributes[i].property.GetValue(item)
                            ? "1"
                            : "0";
                    }
                    else
                    {
                        values[i] = attributes[i].property.GetValue(item);
                    }
                }
                dataTable.Rows.Add(values);
            }
            return dataTable;
        }
    }
}
