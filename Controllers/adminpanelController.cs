using EprojectWebApplication.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EprojectWebApplication.Controllers
{
    public class adminpanelController : Controller
    {

        public ActionResult Dashboard()
        {
            if (Session["abc"] == null)
                return RedirectToAction("Login");

            try
            {
                //ViewBag.AdminName = Session["admin"];
                ViewBag.Totalmdl_Agentsignup = GetCount("tbl_agentsignup");
                ViewBag.Totalmdl_PrivateSeller = GetCount("tbl_peivatsellersignup");
                ViewBag.Totalmdl_postadd = GetCount("tbl_postadds");
                ViewBag.Totaltestcontact = GetCount("tbl_contact");
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"An error occurred while loading dashboard data: {ex.Message}";
            }

            return View();
        }

        // Helper method to get count from any table
        private int GetCount(string tableName)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM {tableName}";

                using (SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;"))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        var result = cmd.ExecuteScalar(); // Use ExecuteScalar to get a single value
                        if (result != null)
                        {
                            return Convert.ToInt32(result); // Convert result to integer and return
                        }
                    }
                }

                return 0; // Return 0 if no result is found
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving count for table {tableName}: {ex.Message}");
            }

        }
           
        
        // GET: adminpanel
        public ActionResult Logout()
        {
            // Clear session
            Session.Clear();
            return RedirectToAction("Login");
        }

      



        public ActionResult PostAdd()
        {
          

            return View();
          
        }
        public ActionResult Category()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Category(mdl_category abc)
        {
            try
            {
                SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
                con.Open();
                SqlCommand cmd = new SqlCommand("insert into tbl_category (category) values ('" + abc.Category + "')", con);
                cmd.ExecuteNonQuery();

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
        // GET: adminpanel/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }
        public ActionResult login()
        {
            return View();
        }


        // GET: adminpanel/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: adminpanel/Create
        [HttpPost]
        public ActionResult Create(mdl_signup abc)
        {
            try
            {
                SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
                con.Open();
                SqlCommand cmd = new SqlCommand("insert into tbl_signup (name,email,contact,password) values ('" + abc.Name + "','" + abc.Email + "','" + abc.Contact + "','" + abc.Password + "')", con);
                cmd.ExecuteNonQuery();

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
        [HttpPost]
        public ActionResult login(mdl_signup lg)
        {
            try
            {
                SqlConnection con = new SqlConnection("server=;initial catalog=adminsh;user=sa;password=aptech;");
                con.Open();
                SqlCommand cmd = new SqlCommand("select * from tbl_signup where email='" + lg.Email + "' and password='" + lg.Password + "' ", con);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    Session["abc"] = lg.Email;
                    return RedirectToAction("Dashboard");
                }
                else
                {
                    
                    return RedirectToAction("login");
                }
            }
            catch
            {
                return View();
            }
        }
      
        // GET: adminpanel/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: adminpanel/Edit/5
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

        // GET: adminpanel/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: adminpanel/Delete/5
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

        public ActionResult Adds()
        {

            SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
            con.Open();
            List<SelectListItem> service_name = new List<SelectListItem>();


            string query = "SELECT id, category FROM tbl_category";
            SqlCommand cmd = new SqlCommand(query, con);

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                service_name.Add(new SelectListItem
                {
                    Value = reader["id"].ToString(),
                    Text = reader["category"].ToString()
                });
            }


            ViewBag.service_name = service_name;

            return View();
        }

        // POST: adminpanel/Create
        [HttpPost]
        public ActionResult Adds(mdl_postadd abc, HttpPostedFileBase file)
        {
            try
            {
                SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
                con.Open();
                SqlCommand cmd = new SqlCommand("insert into tbl_postadds (title,description,price,contact,location,catagory,bedroom,bathroom,sqft,uploadedBy) values ('" + abc.Title + "','" + abc.Description + "','" + abc.Price + "','" + abc.Contact + "','" + abc.Location + "','" + abc.Category + "' ,'" + abc.Bedroom + "','" + abc.Bathroom + "','" + abc.Sqft + "','" + abc.UploadedBy + "')", con);
                cmd.ExecuteNonQuery();
                file.SaveAs(Server.MapPath("~/image/" + abc.Price + ".JPEG"));
                return RedirectToAction("AddsIndex");
                
            }
            catch
            {
                return View();
            }
        }

        public ActionResult AddsIndex()
        {
            SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from tbl_postadds ", con);
            List<mdl_postadd> L = new List<mdl_postadd>();
            mdl_postadd ms = new mdl_postadd();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                L.Add(new mdl_postadd
                {

                    Title = dr["title"].ToString(),
                    Description = dr["description"].ToString(),
                   Price = dr["price"].ToString(),
                    Contact = dr["contact"].ToString(),
                    Location = dr["location"].ToString(),
                    Category = dr["catagory"].ToString(),
                    id = Convert.ToInt32(dr["id"]),
                   Bedroom = Convert.ToInt32(dr["bedroom"]),
                    Bathroom = Convert.ToInt32(dr["bathroom"]),
                    Sqft = Convert.ToInt32(dr["sqft"]),
                    UploadedBy = dr["uploadedBy"].ToString(),


                }); ;
            }

            TempData["A"] = L;
            con.Close();
            return View();
           
        }
        public ActionResult AddsEdit(int id)
        {
            SqlConnection conn = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech");
            conn.Open();
            SqlCommand com = new SqlCommand("Select * from tbl_postadds where id ='" + id + "'", conn);
            SqlDataReader sdr = com.ExecuteReader();
            mdl_postadd fM = new mdl_postadd(); ;
            if (sdr.Read())
            {
                fM = new mdl_postadd();
                fM.Title = Convert.ToString(sdr["title"]);
                fM.Description = Convert.ToString(sdr["description"]);
                fM.Price = Convert.ToString(sdr["price"]);
                fM.Contact = Convert.ToString(sdr["contact"]);
                fM.Location = Convert.ToString(sdr["location"]);
                fM.Category = Convert.ToString(sdr["catagory"]);
                fM.Bedroom = Convert.ToInt32(sdr["bedroom"]);
                fM.Bathroom = Convert.ToInt32(sdr["bathroom"]);
                fM.Sqft = Convert.ToInt32(sdr["sqft"]);
                    fM.UploadedBy = Convert.ToString(sdr["uploadedBy"]);


                // Set image path
                string imagePath = "~/image/" + fM.Price + ".jpeg";
                if (System.IO.File.Exists(Server.MapPath(imagePath)))  // Check if the image exists
                {
                    fM.Image = imagePath; // Assign the existing image path
                }
                else
                {
                    fM.Image = "~/image/default.jpeg"; // Use a default image if no user image exists
                }
            }
            
            return View(fM);
        }

        [HttpPost]
        public ActionResult AddsEdit(int id, mdl_postadd e, HttpPostedFileBase file)
        {
            try
            {
                SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech");
                con.Open();
                SqlCommand com = new SqlCommand("update tbl_postadds set  title='" + e.Title + "', description='" + e.Description + "', price='" + e.Price + "', contact='" + e.Contact + "', location='" + e.Location + "', catagory='" + e.Category + "', bedroom='" + e.Bedroom  + "' , bathroom='" + e.Bathroom  + "'  , sqft='" + e.Sqft  + "', uploadedBy='" + e.UploadedBy  + "' where id ='" + id + "'", con);
                com.ExecuteNonQuery();

                // Step 2: Handle file upload for the profile image
                if (file != null && file.ContentLength > 0)
                {
                    // Step 2a: Delete the old image (if it exists)
                    string oldImagePath = Server.MapPath("~/image/" + e.Price + ".jpeg");
                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);  // Delete the old image if it exists
                    }

                    // Step 2b: Save the new image
                    string newImagePath = Server.MapPath("~/image/" + e.Price + ".jpeg");  // Same as in Create action
                    file.SaveAs(newImagePath);  // Save the new image to the server

                    // Step 2c: Update the imagePath in the model
                    e.Image = "~/image/" + e.Price + ".jpeg";  // Ensure the model has the correct image path
                }
                con.Close();

                return RedirectToAction("AddsIndex");
            }

            catch
            {
                return View();
            }
        }

        public ActionResult AddsDelete(string id)
        {
            SqlConnection conn = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech");
            conn.Open();
            SqlCommand com = new SqlCommand("Select * from tbl_postadds where id ='" + id + "'", conn);
            SqlDataReader sdr = com.ExecuteReader();
            mdl_postadd fM = new mdl_postadd(); ;
            if (sdr.Read())
            {
                fM = new mdl_postadd();
                fM.Title = Convert.ToString(sdr["title"]);
                fM.Description = Convert.ToString(sdr["description"]);
                fM.Price = Convert.ToString(sdr["price"]);
                fM.Contact = Convert.ToString(sdr["contact"]);
                fM.Location = Convert.ToString(sdr["location"]);
                fM.Category = Convert.ToString(sdr["catagory"]);
                fM.Bedroom = Convert.ToInt32(sdr["bedroom"]);
                fM.Bathroom = Convert.ToInt32(sdr["bathroom"]);
                fM.Sqft = Convert.ToInt32(sdr["sqft"]);
                fM.UploadedBy = Convert.ToString(sdr["uploadedBy"]);

                return View(fM);

            }
            conn.Close();

            return View(fM);

        
           
        }
        [HttpPost]
        public ActionResult AddsDelete(int id, mdl_postadd a)
        {
            try
            {
                SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech");
                con.Open();
                SqlCommand com = new SqlCommand("Delete from tbl_postadds where id = '" + id + "'", con);
                SqlCommand com2 = new SqlCommand("Select * from tbl_postadds where id = '" + id + "'", con);
                SqlDataReader sdr = com2.ExecuteReader();
                string p = "";
                if(sdr.Read())
                {
                    p = sdr["Price"].ToString();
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

                return RedirectToAction("AddsIndex");
            }
            catch
            {


                return View();
            }
        }

    }
    
}
