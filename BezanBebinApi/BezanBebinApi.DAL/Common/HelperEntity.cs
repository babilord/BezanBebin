using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace rentazon.DAL.Common
{
    public class HelperEntity
    {
        public static async Task<List<T>> ExecuteQueryList<T>(DbCommand command) where T : class, new()
        {
            command.CommandTimeout = 60000;
            using (var reader = await command.ExecuteReaderAsync())
            {
                var lst = new List<T>();
                var lstColumns = new T().GetType().GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).ToList();
                while (await reader.ReadAsync())
                {
                    var newObject = new T();
                    for (var i = 0; i < reader.FieldCount; i++)
                    {
                        var name = reader.GetName(i);
                        PropertyInfo prop = lstColumns.FirstOrDefault(a => a.Name.ToLower().Equals(name.ToLower()));
                        if (prop == null)
                        {
                            continue;
                        }
                        var val = reader.IsDBNull(i) ? null : reader[i];
                        try { prop.SetValue(newObject, val, null); } catch { prop.SetValue(newObject, null, null); }
                    }
                    lst.Add(newObject);
                }

                return lst;
            }
        }


        public static async Task<T> ExecuteQuery<T>(DbCommand command) where T : class, new()
        {
            using (var reader = await command.ExecuteReaderAsync())
            {
                var obj = new T();
                var lstColumns = new T().GetType().GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).ToList();
                while (await reader.ReadAsync())
                {
                    var newObject = new T();
                    for (var i = 0; i < reader.FieldCount; i++)
                    {
                        var name = reader.GetName(i);
                        PropertyInfo prop = lstColumns.FirstOrDefault(a => a.Name.ToLower().Equals(name.ToLower()));
                        if (prop == null)
                        {
                            continue;
                        }
                        var val = reader.IsDBNull(i) ? null : reader[i];
                        try { prop.SetValue(newObject, val, null); } catch { prop.SetValue(newObject, null, null); }
                    }
                    obj = newObject;
                }

                return obj;
            }
        }
    }
}
