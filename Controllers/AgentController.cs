using EprojectWebApplication.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EprojectWebApplication.Controllers
{
    public class AgentController : Controller
    {
        public ActionResult Dashboard()
        {
            if (Session["abc"] == null)
            {
                return RedirectToAction("AgentLogin");
            }
            else
            {
                return View();
            }

        }
        // GET: Agent
        public ActionResult Index()
        {
            return View();
        }

        // GET: Agent/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }
        public ActionResult Agentlogin()
        {
            return View();
        }

        // GET: Agent/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Agent/Create
        [HttpPost]
        public ActionResult Create(Agentsignup abc, HttpPostedFileBase file)
        {
            try
            {
                SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
                con.Open();
                SqlCommand cmd = new SqlCommand("insert into tbl_agentsignup (name,email,contact,password) values ('" + abc.Name + "','" + abc.Email + "','" + abc.Contact + "','" + abc.Password + "')", con);
                cmd.ExecuteNonQuery();
                file.SaveAs(Server.MapPath("~/image/" + abc.Email + ".JPEG"));
                return RedirectToAction("AgentIndex");

                
            }
            catch
            {
                return View();
            }
        }
        public ActionResult AgentIndex()
        {
            SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from tbl_agentsignup ", con);
            List<Agentsignup> L = new List<Agentsignup>();
            Agentsignup ms = new Agentsignup();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                L.Add(new Agentsignup
                {

                   Name = dr["name"].ToString(),
                  Email = dr["email"].ToString(),
          
                    Contact = dr["contact"].ToString(),
                    Password = dr["password"].ToString(),
                 
                    id = Convert.ToInt32(dr["id"]),
                    Status = dr["status"].ToString()

                }); 
            }

            TempData["A"] = L;
            con.Close();
            return View();

        }
        public ActionResult Approve_Smart(int id)
        {
            act(id);
            return RedirectToAction("AgentIndex");
        }

        public ActionResult Unapprove_Smart(int id)
        {
            unact(id);
            return RedirectToAction("AgentIndex");
        }
        public void act(int xyz)
        {
            SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
            con.Open();
            SqlCommand cmd = new SqlCommand("Update tbl_agentsignup set status= 'active' where id =" + xyz, con);
            cmd.Parameters.AddWithValue("@id", xyz);
            cmd.ExecuteNonQuery();
            Response.Write("<script>alert('You Request is Approved')</script>");
        }

        public void unact(int xz)
        {
            SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
            con.Open();
            SqlCommand cmd = new SqlCommand("Update tbl_agentsignup set status= 'not active' where id =" + xz, con);
            cmd.Parameters.AddWithValue("@id", xz);
            cmd.ExecuteNonQuery();
            Response.Write("<script>alert('You Request is Approved')</script>");
        }



        public ActionResult AgentEdit(int id)
        {
            SqlConnection conn = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech");
            conn.Open();
            SqlCommand com = new SqlCommand("Select * from tbl_agentsignup where id ='" + id + "'", conn);
            SqlDataReader sdr = com.ExecuteReader();
            Agentsignup fM = new Agentsignup(); ;
            if (sdr.Read())
            {
                fM = new Agentsignup();
                fM.Name = Convert.ToString(sdr["name"]);
                fM.Email = Convert.ToString(sdr["email"]);
                fM.Contact = Convert.ToString(sdr["contact"]);
                fM.Password = Convert.ToString(sdr["password"]);
              
                // Set image path
                string imagePath = "~/image/" + fM.Email + ".jpeg";
                if (System.IO.File.Exists(Server.MapPath(imagePath)))  // Check if the image exists
                {
                    fM.image = imagePath; // Assign the existing image path
                }
                else
                {
                    fM.image = "~/image/default.jpeg"; // Use a default image if no user image exists
                }
            }

            return View(fM);
        }

        [HttpPost]
        public ActionResult AgentEdit(int id, Agentsignup e, HttpPostedFileBase file)
        {
            try
            {
                SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech");
                con.Open();
                SqlCommand com = new SqlCommand("update tbl_agentsignup set name='" + e.Name + "', email='" + e.Email + "', contact='" + e.Contact + "', password='" + e.Password +  "' where id ='" + id + "'", con);
                com.ExecuteNonQuery();

                // Step 2: Handle file upload for the profile image
                if (file != null && file.ContentLength > 0)
                {
                    // Step 2a: Delete the old image (if it exists)
                    string oldImagePath = Server.MapPath("~/Image/" + e.Email + ".jpeg");
                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);  // Delete the old image if it exists
                    }

                    // Step 2b: Save the new image
                    string newImagePath = Server.MapPath("~/Image/" + e.Email + ".jpeg");  // Same as in Create action
                    file.SaveAs(newImagePath);  // Save the new image to the server

                    // Step 2c: Update the imagePath in the model
                    e.image = "~/Image/" + e.Email + ".jpeg";  // Ensure the model has the correct image path
                }
                con.Close();

                return RedirectToAction("AgentIndex");
            }

            catch
            {
                return View();
            }
        }

        public ActionResult AgentDelete(string id)
        {
            SqlConnection conn = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech");
            conn.Open();
            SqlCommand com = new SqlCommand("Select * from tbl_agentsignup where id ='" + id + "'", conn);
            SqlDataReader sdr = com.ExecuteReader();
            Agentsignup fM = new Agentsignup(); ;
            if (sdr.Read())
            {
                fM = new Agentsignup();
                fM.Name = Convert.ToString(sdr["name"]);
                fM.Email = Convert.ToString(sdr["email"]);
                fM.Contact = Convert.ToString(sdr["contact"]);
                fM.Password = Convert.ToString(sdr["password"]);


                return View(fM);

            }
            conn.Close();

            return View(fM);



        }
        [HttpPost]
        public ActionResult AgentDelete(int id, Agentsignup a)
        {
            try
            {
                SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech");
                con.Open();
                SqlCommand com = new SqlCommand("Delete from tbl_agentsignup where id = '" + id + "'", con);
                SqlCommand com2 = new SqlCommand("Select * from tbl_agentsignup where id = '" + id + "'", con);
                SqlDataReader sdr = com2.ExecuteReader();
                string p = "";
                if (sdr.Read())
                {
                    p = sdr["email"].ToString();
                }
                sdr.Close();
                string imagePath = Server.MapPath("~/image/" + p + ".JPEG");

                // If the image exists, delete it
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }

                com.ExecuteNonQuery();
                con.Close();

                return RedirectToAction("AgentIndex");
            }
            catch
            {


                return View();
            }
        }
        [HttpPost]
        public ActionResult Agentlogin(Agentsignup lg)
        {
            try
            {
                SqlConnection con = new SqlConnection("server=;initial catalog=adminsh;user=sa;password=aptech;");
                con.Open();
                SqlCommand cmd = new SqlCommand("select * from tbl_agentsignup where email='" + lg.Email + "' and password='" + lg.Password + "' ", con);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    Session["abc"] = lg.Email;
                    return RedirectToAction("Dashboard");
                }
                else
                {
                    return RedirectToAction("Agentlogin");
                }
            }
            catch
            {
                return View();
            }
        }

        // GET: Agent/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Agent/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Agent/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Agent/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
