using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class HistoryInsert
    {
        public T FetchSingleData<T>(SqlConnection connection, SqlCommand command, string tableName, string pkColumnName, int idValue) where T : new()
        {
            T model = default(T);
            try
            {
                string query = $"SELECT * FROM {tableName} WHERE {pkColumnName} = @Id";
                command.Parameters.Clear();
                command.Parameters.AddWithValue("@Id", idValue);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        model = new T();
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            PropertyInfo property = typeof(T).GetProperty(reader.GetName(i), BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                            if (property != null && !reader.IsDBNull(i))
                            {
                                object value = reader.GetValue(i);
                                if (property.PropertyType.IsGenericType && property.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>))
                                {
                                    value = Convert.ChangeType(value, Nullable.GetUnderlyingType(property.PropertyType));
                                }
                                property.SetValue(model, value);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching data from the database: {ex.Message}");
            }
            finally
            {
                command.Dispose();
                connection.Dispose();
            }
            return model;
        }

        public List<T> FetchListData<T>(SqlConnection connection, SqlCommand command, string tableName, string pkColumnName, int idValue) where T : new()
        {
            List<T> data = new List<T>();
            try
            {
                string query = $"SELECT * FROM {tableName} WHERE {pkColumnName} = @Id";
                command.Parameters.Clear();
                command.Parameters.AddWithValue("@Id", idValue);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        T model = new T();
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            PropertyInfo property = typeof(T).GetProperty(reader.GetName(i), BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                            if (property != null && !reader.IsDBNull(i))
                            {
                                object value = reader.GetValue(i);
                                property.SetValue(model, value);
                            }
                        }
                        data.Add(model);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching data from the database: {ex.Message}");
            }
            return data;
        }

        public DataTable CompareModels<T>(T oldModel, T newModel)
        {
            DataTable changesTable = new DataTable();
            var properties = typeof(T).GetProperties();

            changesTable.Columns.Add("PropertyName", typeof(string));
            changesTable.Columns.Add("OldValue", typeof(object));
            changesTable.Columns.Add("NewValue", typeof(object));

            foreach (var property in properties)
            {
                object oldValue = property.GetValue(oldModel);
                object newValue = property.GetValue(newModel);
                if (!object.Equals(oldValue, newValue))
                {
                    changesTable.Rows.Add(property.Name, oldValue, newValue);
                }
            }
            return changesTable;
        }

        public string InsertChangesIntoDatabase(DataTable changesList, string TableName, int TblPrimaryKey, string AddedBy,
                                             SqlConnection connection, SqlTransaction transaction, SqlCommand command)
        {
            try
            {
                foreach (DataRow row in changesList.Rows)
                {
                    if (!string.Equals(row["PropertyName"], "AddedBy") && !string.Equals(row["PropertyName"], "AddedOn"))
                    {
                        string insertQuery = "INSERT INTO tDataAltTracker(FieldName, OldValue, NewValue, TableName, TblPrimaryKey, Remarks, EditedBy, EditedOn) " +
                                             "VALUES (@FieldName, @OldValue, @NewValue, @TableName, @TblPrimaryKey, @Remarks, @EditedBy, @EditedOn)";

                        command.CommandText = insertQuery;
                        command.CommandType = CommandType.Text;
                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@FieldName", row["PropertyName"]);
                        command.Parameters.AddWithValue("@OldValue", row["OldValue"]);
                        command.Parameters.AddWithValue("@NewValue", row["NewValue"]);
                        command.Parameters.AddWithValue("@TableName", TableName);
                        command.Parameters.AddWithValue("@TblPrimaryKey", TblPrimaryKey);
                        command.Parameters.AddWithValue("@Remarks", "");
                        command.Parameters.AddWithValue("@EditedBy", AddedBy);
                        command.Parameters.AddWithValue("@EditedOn", DateTime.Now);
                        command.ExecuteNonQuery();
                    }
                }
                return "1";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public string CombineAndInsertChanges<T>(T oldModel, T newModel, string tableName, int tblPrimaryKey, string addedBy,
                                                    SqlConnection connection, SqlTransaction transaction, SqlCommand command)
        {
            DataTable changesTable = CompareModels(oldModel, newModel);
            string response = InsertChangesIntoDatabase(changesTable, tableName, tblPrimaryKey, addedBy, connection, transaction, command);
            return response;
        }
    }
}
