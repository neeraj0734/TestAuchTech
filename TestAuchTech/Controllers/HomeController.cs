using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TestAuchTech.Models;

namespace TestAuchTech.Controllers
{
    public class HomeController : Controller
    {
        string CString = ConfigurationManager.ConnectionStrings["Default"].ConnectionString;
        public ActionResult Index()
        {
            DataTable dt = new DataTable();
           
            using(SqlConnection con = new SqlConnection(CString))
            {
                SqlCommand cmd = new SqlCommand("SP_Employee", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action",1);
                con.Open();
                
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dt);
                con.Close();

            }
            return View(dt);
        }

        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.department = DepartmentList();
            return View();
        }

        [HttpPost]
        public ActionResult Create(Employee employee)
        {
            using (SqlConnection con = new SqlConnection(CString))
            {
                SqlCommand cmd = new SqlCommand("SP_Employee", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", 3);
                cmd.Parameters.AddWithValue("@Name", employee.Name);
                cmd.Parameters.AddWithValue("@Email", employee.Email);
                cmd.Parameters.AddWithValue("@Did", employee.Did);
                cmd.Parameters.AddWithValue("@Salary", employee.Salary);
                cmd.Parameters.AddWithValue("@Joindate", employee.Joindate);

                con.Open();

                int res = cmd.ExecuteNonQuery();
                if(res> 0)
                {
                    return RedirectToAction("Index");
                }
                con.Close();

            }
            return View();
        }

        [HttpGet]
        public ActionResult Edit(int Id)
        {
            Employee employee = new Employee();
            using (SqlConnection con = new SqlConnection(CString))
            {
                SqlCommand cmd = new SqlCommand("SP_Employee", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", 2);
                cmd.Parameters.AddWithValue("@Id", Id);
                
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    employee.Id = Convert.ToInt32(reader["Id"]);
                    employee.Name = reader["Name"].ToString();
                    employee.Email = reader["Email"].ToString();
                    employee.Did = Convert.ToInt32(reader["Did"]);
                    employee.Salary = reader["Salary"].ToString();
                    employee.Joindate = (DateTime)reader["Joindate"];
                }
                con.Close();

            }
            ViewBag.department = DepartmentList();
            ViewBag.emp = employee;
            return View();
        }

        [HttpPost]
        public ActionResult Edit(Employee employee)
        {
            using (SqlConnection con = new SqlConnection(CString))
            {
                SqlCommand cmd = new SqlCommand("SP_Employee", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", 4);
                cmd.Parameters.AddWithValue("@Id", employee.Id);
                cmd.Parameters.AddWithValue("@Name", employee.Name);
                cmd.Parameters.AddWithValue("@Email", employee.Email);
                cmd.Parameters.AddWithValue("@Did", employee.Did);
                cmd.Parameters.AddWithValue("@Salary", employee.Salary);
                cmd.Parameters.AddWithValue("@Joindate", employee.Joindate);

                con.Open();
                int res = cmd.ExecuteNonQuery();
                if (res > 0)
                {
                    ViewBag.udpateSuccess = "Record updated successfullly";
                    return RedirectToAction("Index");
                }
                ViewBag.udpatefail = "Unable to update record";
                con.Close();

            }
            return View();
        }
        public ActionResult Delete(int Id)
        {
            using (SqlConnection con = new SqlConnection(CString))
            {
                SqlCommand cmd = new SqlCommand("SP_Employee", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", 5);
                cmd.Parameters.AddWithValue("@Id", Id);
                
                con.Open();
                int res = cmd.ExecuteNonQuery();
                if (res > 0)
                {
                    return Json(new {sms="Record delted successfully!"});
                }
                ViewBag.udpatefail = "Unable to update record";
                con.Close();

            }
            return View();
        }

        public DataTable DepartmentList()
        {
            string Query = "select Did, Dname from Department";
            DataTable dataTable = new DataTable();
            using (SqlConnection con = new SqlConnection(CString))
            {
                SqlCommand cmd = new SqlCommand(Query, con);

                con.Open();
                SqlDataAdapter ad = new SqlDataAdapter(cmd);
                ad.Fill(dataTable);
                con.Close();

                return dataTable;
            }
        }
        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}