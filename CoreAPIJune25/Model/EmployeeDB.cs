using System.Data;
using System.Data.SqlClient;
namespace CoreAPIJune25.Model
{
    public class EmployeeDB
    {
        SqlConnection con = new SqlConnection(@"server=LAPTOP-ULUCN4Q9\SQLEXPRESS02;database=ASP_Core;Integrated Security=true");
        public string InsertDB(EmployeeDTO objcls)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_DBInsert", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@empna", objcls.ename); //get
                cmd.Parameters.AddWithValue("@empaddr", objcls.eaddr);
                cmd.Parameters.AddWithValue("@empsal", objcls.esal);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                return ("Inserted successfully");
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                return ex.Message.ToString();
            }
        }
        public string UpdateDB(Employee emp)
        {
            string retVal = "";
            try
            {
                SqlCommand cmd = new SqlCommand("sp_update", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("eid", emp.Id);
                cmd.Parameters.AddWithValue("esal", emp.esal);
                cmd.Parameters.AddWithValue("eaddr", emp.eaddr);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                retVal = ("Ok...updated");
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                return (ex.Message);
            }
            return (retVal);
        }
        public List<Employee> SelectDB()
        {
            var list = new List<Employee>();
            try
            {
                SqlCommand cmd = new SqlCommand("sp_selectAll", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    var obj = new Employee
                    {
                        Id = Convert.ToInt32(sdr["Emp_Id"]),
                        ename = sdr["Emp_Name"].ToString(),
                        eaddr = sdr["Emp_Address"].ToString(),
                        esal = sdr["Emp_Salary"].ToString(),
                    };
                    list.Add(obj);
                }
                con.Close();
                return list;// ("OK...");
            }
            catch (Exception)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                throw;
            }
            //return list;
        }

        public string DeleteDB(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_delete", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id); //get
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                return ("Ok.......");
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                return ex.Message.ToString();
            }
        }
    }
}
