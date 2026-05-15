using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;
namespace BDStickers
{
    internal class DB
    {
        private static string DbPath =>
            Path.Combine(Application.StartupPath, "Shop.accdb");

        public static string ConnectionString =>
            $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={DbPath};";

        public static DataTable GetTable(string query)
        {
            using (OleDbConnection conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();

                OleDbDataAdapter adapter = new OleDbDataAdapter(query, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);

                return table;
            }
        }

        public static void Execute(string query, params object[] values)
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(ConnectionString))
                {
                    conn.Open();

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        foreach (object value in values)
                        {
                            cmd.Parameters.AddWithValue("?", value);
                        }

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка SQL:\n" + query +
                    "\n\nЗначения:\n" + string.Join("\n", values) +
                    "\n\nОшибка:\n" + ex.Message
                );

                throw;
            }
        }

        public static int ExecuteScalarInt(string query, params object[] values)
        {
            using (OleDbConnection conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();

                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                {
                    foreach (object value in values)
                    {
                        cmd.Parameters.AddWithValue("?", value);
                    }

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }
    }
}
