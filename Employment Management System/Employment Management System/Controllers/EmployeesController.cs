using Employment_Management_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Employment_Management_System.Controllers
{
   

    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {

        string constr;
        public EmployeesController(IConfiguration config)
        {
            constr = config.GetConnectionString("DevConnection");
        }

        // GET: api/<EmployeesController>
        [HttpGet]
        public IActionResult Get()
        {
            List<EmployeesModel> Employees = new List<EmployeesModel>();
            SqlConnection connection = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Sp_GetAllData", connection);
            connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Employees.Add(new EmployeesModel
                {
                    EmployeeId = Convert.ToInt32(reader["EmployeeId"]),
                    EmployeeName = reader["EmployeeName"].ToString(),
                    Department = reader["Department"].ToString(),
                    Salary = Convert.ToInt32(reader["Salary"]),
                    Email = reader["Email"].ToString(),
                    PhoneNumber = Convert.ToInt64(reader["PhoneNumber"]),
                    Gender= reader["Gender"].ToString(),
                    City= reader["City"].ToString(),
                    State= reader["State"].ToString(),
                    Country= reader["Country"].ToString(),
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                });
            }
            connection.Close();
            return Ok(Employees);
        }

        // GET api/<EmployeesController>/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            EmployeesModel Employee = new EmployeesModel();
            SqlConnection connection = new SqlConnection(constr);
            string Query = "Sp_GetSingleData";
            SqlCommand cmd = new SqlCommand(Query, connection);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", id);
            connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read()) {

                Employee = new EmployeesModel
                {
                    EmployeeId = Convert.ToInt32(reader["EmployeeId"]),
                    EmployeeName = reader["EmployeeName"].ToString(),
                    Department = reader["Department"].ToString(),
                    Salary = Convert.ToInt32(reader["Salary"]),
                    Email = reader["Email"].ToString(),
                    PhoneNumber = Convert.ToInt64(reader["PhoneNumber"]),
                    Gender = reader["Gender"].ToString(),
                    City = reader["City"].ToString(),
                    State = reader["State"].ToString(),
                    Country = reader["Country"].ToString(),
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                };
            }
            connection.Close();
            return Ok(Employee);
        }

        // POST api/<EmployeesController>
        [HttpPost]
        public IActionResult Post([FromBody] EmployeesModel employeesModel)
        {
           if(ModelState.IsValid)
            {
                SqlConnection connection = new SqlConnection(constr);
                string query = "Sp_InsertData";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmployeeName", employeesModel.EmployeeName);
                cmd.Parameters.AddWithValue("@Department", employeesModel.Department);
                cmd.Parameters.AddWithValue("@Salary", employeesModel.Salary);
                cmd.Parameters.AddWithValue("@Email", employeesModel.Email);
                cmd.Parameters.AddWithValue("PhoneNumber", employeesModel.PhoneNumber);
                cmd.Parameters.AddWithValue("@Gender", employeesModel.Gender);
                cmd.Parameters.AddWithValue("@City", employeesModel.City);
                cmd.Parameters.AddWithValue("@State", employeesModel.State);
                cmd.Parameters.AddWithValue("@Country", employeesModel.Country);
                cmd.Parameters.AddWithValue("@CreatedAt", employeesModel.CreatedAt);
                connection.Open();

                cmd.ExecuteNonQuery();

                connection.Close();
                return Ok();
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        // PUT api/<EmployeesController>/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] EmployeesModel employeesModel)
        {
            if (ModelState.IsValid)
            {

                SqlConnection connection = new SqlConnection(constr);
                string query = "Sp_UpdateData";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmployeeId", id);
                cmd.Parameters.AddWithValue("@EmployeeName", employeesModel.EmployeeName);
                cmd.Parameters.AddWithValue("@Department", employeesModel.Department);
                cmd.Parameters.AddWithValue("@Salary", employeesModel.Salary);
                cmd.Parameters.AddWithValue("@Email", employeesModel.Email);
                cmd.Parameters.AddWithValue("@PhoneNumber", employeesModel.PhoneNumber);
                cmd.Parameters.AddWithValue("@Gender", employeesModel.Gender);
                cmd.Parameters.AddWithValue("@City", employeesModel.City);
                cmd.Parameters.AddWithValue("@State", employeesModel.State);
                cmd.Parameters.AddWithValue("@Country", employeesModel.Country);
                cmd.Parameters.AddWithValue("@CreatedAt", employeesModel.CreatedAt);
                connection.Open();

                cmd.ExecuteNonQuery();

                connection.Close();
                return Ok();
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        // DELETE api/<EmployeesController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {

            SqlConnection connection = new SqlConnection(constr);
            string query = "Sp_DeleteData";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", id);
            connection.Open();

            cmd.ExecuteNonQuery();

            connection.Close();
            return Ok();
        }
    }
}
