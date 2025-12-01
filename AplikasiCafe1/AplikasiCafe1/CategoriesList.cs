using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Data; 

namespace AplikasiCafe1
{
    internal class CategoriesList
    {
        string connection = @"Data Source=LAPTOP-CD66I1C1;Initial Catalog=aplikasilaundri;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        public int ID { set; get; }
        public string category { set; get; }
        public string status { set; get; }
        public string DateInsert { set; get; }

        public List<CategoriesList> CategorieslistData()
        {
            List<CategoriesList> ListData = new List<CategoriesList>();

            using (SqlConnection connect = new SqlConnection(connection))
            {
                connect.Open();

                string SelectData = "SELECT id, category, status, date_insert FROM categories"; 

                using (SqlCommand cmd = new SqlCommand(SelectData, connect))
                {
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        
                        CategoriesList cData = new CategoriesList();

                        cData.ID = reader.GetInt32(reader.GetOrdinal("id"));

                      
                        cData.category = reader["category"].ToString();

                        cData.status = reader["status"].ToString();

                       
                        cData.DateInsert = reader.GetDateTime(reader.GetOrdinal("date_insert")).ToString();

                        ListData.Add(cData);
                    }
                }
            }
            return ListData; 
        }
    }
}