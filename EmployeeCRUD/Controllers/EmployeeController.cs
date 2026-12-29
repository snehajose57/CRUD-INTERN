
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using EmployeeCRUD.Models;
using EmployeeCRUD.Data;

namespace EmployeeCRUD.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly DatabaseConnection _db;

        public EmployeeController(DatabaseConnection db)
        {
            _db = db;
        }


        public IActionResult Index()
        {
            List<Employee> employees = new List<Employee>();

            using (SqlConnection connection = _db.GetConnection())
            {
                string query = "SELECT * FROM Employees";

                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Employee employee = new Employee();

                    employee.Id = Convert.ToInt32(reader["Id"]);
                    employee.Name = reader["Name"].ToString()!;
                    employee.Email = reader["Email"].ToString()!;
                    employee.Department = reader["Department"].ToString()!;
                    employee.Salary = Convert.ToDecimal(reader["Salary"]);

                    employees.Add(employee);
                }

                reader.Close();
            }

            return View(employees);
        }
        // Display the Create Employee form
        public IActionResult Create()
        {
            return View();
        }

        // Save the new employee
        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            using (SqlConnection connection = _db.GetConnection())
            {
                string query = "INSERT INTO Employees (Name, Email, Department, Salary) VALUES (@Name, @Email, @Department, @Salary)";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@Name", employee.Name);
                command.Parameters.AddWithValue("@Email", employee.Email);
                command.Parameters.AddWithValue("@Department", employee.Department);
                command.Parameters.AddWithValue("@Salary", employee.Salary);

                connection.Open();
                command.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
        // Display employee details for editing
        public IActionResult Edit(int id)
        {
            Employee employee = new Employee();

            using (SqlConnection connection = _db.GetConnection())
            {
                string query = "SELECT * FROM Employees WHERE Id = @Id";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", id);

                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    employee.Id = Convert.ToInt32(reader["Id"]);
                    employee.Name = reader["Name"].ToString()!;
                    employee.Email = reader["Email"].ToString()!;
                    employee.Department = reader["Department"].ToString()!;
                    employee.Salary = Convert.ToDecimal(reader["Salary"]);
                }
                else
                {
                    return NotFound();
                }

                reader.Close();
            }

            return View(employee);
        }

        // Update employee details
        [HttpPost]
        public IActionResult Edit(Employee employee)
        {
            using (SqlConnection connection = _db.GetConnection())
            {
                string query = @"UPDATE Employees
                         SET Name = @Name,
                             Email = @Email,
                             Department = @Department,
                             Salary = @Salary
                         WHERE Id = @Id";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@Id", employee.Id);
                command.Parameters.AddWithValue("@Name", employee.Name);
                command.Parameters.AddWithValue("@Email", employee.Email);
                command.Parameters.AddWithValue("@Department", employee.Department);
                command.Parameters.AddWithValue("@Salary", employee.Salary);

                connection.Open();
                command.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
        // Delete employee
        public IActionResult Delete(int id)
        {
            using (SqlConnection connection = _db.GetConnection())
            {
                string query = "DELETE FROM Employees WHERE Id = @Id";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@Id", id);

                connection.Open();
                command.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
        // Display details of a single employee
        public IActionResult Details(int id)
        {
            Employee employee = new Employee();

            using (SqlConnection connection = _db.GetConnection())
            {
                string query = "SELECT * FROM Employees WHERE Id = @Id";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", id);

                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    employee.Id = Convert.ToInt32(reader["Id"]);
                    employee.Name = reader["Name"].ToString()!;
                    employee.Email = reader["Email"].ToString()!;
                    employee.Department = reader["Department"].ToString()!;
                    employee.Salary = Convert.ToDecimal(reader["Salary"]);
                }
                else
                {
                    return NotFound();
                }

                reader.Close();
            }

            return View(employee);
        }

    }
}
