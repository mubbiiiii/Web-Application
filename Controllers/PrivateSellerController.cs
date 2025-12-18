using EprojectWebApplication.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web;
using System.Web.Mvc;

namespace EprojectWebApplication.Controllers
{
    public class PrivateSellerController : Controller
    {
        public ActionResult Dashboard()
        {
            if (Session["abc"] == null)
            {
                return RedirectToAction("PrivateSellerlogin");
            }
            else
            {
                return View();
            }

        }
        // GET: PrivateSeller
        public ActionResult Index()
        {
            SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from tbl_peivatsellersignup ", con);
            List<mdl_PrivateSeller> L = new List<mdl_PrivateSeller>();
            mdl_PrivateSeller ms = new mdl_PrivateSeller();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                L.Add(new mdl_PrivateSeller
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
            return RedirectToAction("Index");
        }

        public ActionResult Unapprove_Smart(int id)
        {
            unact(id);
            return RedirectToAction("Index");
        }
        public void act(int xyz)
        {
            SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
            con.Open();
            SqlCommand cmd = new SqlCommand("Update tbl_peivatsellersignup set status= 'active' where id =" + xyz, con);
            cmd.ExecuteNonQuery();
            Response.Write("<script>alert('You Request is Approved')</script>");
        }

        public void unact(int xz)
        {
            SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
            con.Open();
            SqlCommand cmd = new SqlCommand("Update tbl_peivatsellersignup set status= 'not active' where id =" + xz, con);
            cmd.ExecuteNonQuery();
            Response.Write("<script>alert('You Request is Approved')</script>");
        }



        // GET: PrivateSeller/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: PrivateSeller/Create
        public ActionResult PrivateSellerSignup()
        {
            return View();
        }

        // POST: PrivateSeller/Create
        [HttpPost]
        public ActionResult PrivateSellerSignup(mdl_PrivateSeller abc, HttpPostedFileBase file)
        {
            try
            {
                SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
                con.Open();
                SqlCommand cmd = new SqlCommand("insert into tbl_peivatsellersignup (name,email,contact,password) values ('" + abc.Name + "','" + abc.Email + "','" + abc.Contact + "','" + abc.Password + "')", con);
                cmd.ExecuteNonQuery();
                file.SaveAs(Server.MapPath("~/image/" + abc.Email + ".JPEG"));
                return RedirectToAction("Index");


              
            }
            catch
            {
                return View();
            }
        }
        public ActionResult PrivateSellerlogin()
        {
            return View();
        }

        [HttpPost]
        public ActionResult PrivateSellerlogin(Agentsignup lg)
        {
            try
            {
                SqlConnection con = new SqlConnection("server=;initial catalog=adminsh;user=sa;password=aptech;");
                con.Open();
                SqlCommand cmd = new SqlCommand("select * from tbl_peivatsellersignup where email='" + lg.Email + "' and password='" + lg.Password + "' ", con);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    Session["abc"] = lg.Email;
                    return RedirectToAction("Dashboard");
                }
                else
                {
                    return RedirectToAction("PrivateSellerlogin");
                }
            }
            catch
            {
                return View();
            }
        }
        // GET: PrivateSeller/Edit/5
        public ActionResult Edit(int id)
        {
            SqlConnection conn = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech");
            conn.Open();
            SqlCommand com = new SqlCommand("Select * from tbl_peivatsellersignup where id ='" + id + "'", conn);
            SqlDataReader sdr = com.ExecuteReader();
            mdl_PrivateSeller fM = new mdl_PrivateSeller(); ;
            if (sdr.Read())
            {
                fM = new mdl_PrivateSeller();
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

        // POST: PrivateSeller/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, mdl_PrivateSeller e, HttpPostedFileBase file)
        {
            try
            {
                SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech");
                con.Open();
                SqlCommand com = new SqlCommand("update tbl_peivatsellersignup set name='" + e.Name + "', email='" + e.Email + "', contact='" + e.Contact + "', password='" + e.Password + "' where id ='" + id + "'", con);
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

                return RedirectToAction("Index");
            }

            catch
            {
                return View();
            }
        }

        // GET: PrivateSeller/Delete/5
        public ActionResult Delete(int id)
        {
            SqlConnection conn = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech");
            conn.Open();
            SqlCommand com = new SqlCommand("Select * from tbl_peivatsellersignup where id ='" + id + "'", conn);
            SqlDataReader sdr = com.ExecuteReader();
            mdl_PrivateSeller fM = new mdl_PrivateSeller(); ;
            if (sdr.Read())
            {
                fM = new mdl_PrivateSeller();
                fM.Name = Convert.ToString(sdr["name"]);
                fM.Email = Convert.ToString(sdr["email"]);
                fM.Contact = Convert.ToString(sdr["contact"]);
                fM.Password = Convert.ToString(sdr["password"]);


                return View(fM);

            }
            conn.Close();

            return View(fM);
         }

        // POST: PrivateSeller/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, mdl_PrivateSeller collection)
        {
            try
            {
                SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech");
                con.Open();
                SqlCommand com = new SqlCommand("Delete from tbl_peivatsellersignup where id = '" + id + "'", con);
                SqlCommand com2 = new SqlCommand("Select * from tbl_peivatsellersignup where id = '" + id + "'", con);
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

                return RedirectToAction("Index");
            }
            catch
            {


                return View();
            }
        }
    }
}
