using EprojectWebApplication.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Collections;

namespace EprojectWebApplication.Controllers
{
    public class UserController : Controller
    {
        // GET: User
        public ActionResult Index()
        {


            SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
            con.Open();
            SqlCommand cmd = new SqlCommand("Select * from tbl_category", con);
            List<mdl_category> L = new List<mdl_category>();
            mdl_postadd ms = new mdl_postadd();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                L.Add(new mdl_category
                {


                    Category = dr["category"].ToString(),


                }); ;
            }

            TempData["A"] = L;
            dr.Close();
            SqlCommand cmd1 = new SqlCommand("select * from tbl_AboutUs where id ='1' ", con);
            SqlDataReader sdr2 = cmd1.ExecuteReader();
            List<mdl_aboutus> Lm = new List<mdl_aboutus>();

            if (sdr2.Read())
            {

                Lm.Add(new mdl_aboutus
                {


                    Title = sdr2["title"].ToString(),
                    Description = sdr2["description"].ToString(),


                }); ;



            }
            TempData["B"] = Lm;
            sdr2.Close();

            SqlCommand cmd2 = new SqlCommand("select * from tbl_postadds ", con);
            SqlDataReader dr3 = cmd2.ExecuteReader();
            List<mdl_postadd> Ln = new List<mdl_postadd>();

            while (dr3.Read())
            {
                Ln.Add(new mdl_postadd
                {

                    Title = dr3["title"].ToString(),
                    Description = dr3["description"].ToString(),
                    Price = dr3["price"].ToString(),
                    Contact = dr3["contact"].ToString(),
                    Location = dr3["location"].ToString(),
                    Category = dr3["catagory"].ToString(),
                    id = Convert.ToInt32(dr3["id"]),
                    Bedroom = Convert.ToInt32(dr3["bedroom"]),
                    Bathroom = Convert.ToInt32(dr3["bathroom"]),
                    Sqft = Convert.ToInt32(dr3["sqft"]),
                    UploadedBy = dr3["uploadedBy"].ToString(),


                }); ;
            }

            TempData["C"] = Ln;
            dr3.Close();

            SqlCommand cmd4 = new SqlCommand("select * from tbl_agentsignup where status = 'active' ", con);
            List<Agentsignup> Lv = new List<Agentsignup>();
            Agentsignup ms3 = new Agentsignup();
            SqlDataReader dr4 = cmd4.ExecuteReader();
            while (dr4.Read())
            {
                Lv.Add(new Agentsignup
                {

                    Name = dr4["name"].ToString(),
                    Email = dr4["email"].ToString(),

                    Contact = dr4["contact"].ToString(),
                    Password = dr4["password"].ToString(),

                    id = Convert.ToInt32(dr4["id"]),

                });
            }

            TempData["D"] = Lv;
            con.Close();
            return View();


        }

        // GET: User/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: User/Create
        public ActionResult Create()
        {
            return View();
        }
        public ActionResult aboutus()
        {

            SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech");
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from tbl_AboutUs where id ='1' ", con);
            SqlDataReader sdr = cmd.ExecuteReader();
            mdl_aboutus fM = new mdl_aboutus();
            if (sdr.Read())
            {
                fM = new mdl_aboutus();
                fM.Title = Convert.ToString(sdr["title"]);
                fM.Description = Convert.ToString(sdr["description"]);



            }
            return View(fM);


        }

        public ActionResult contact()
        {
            return View();
        }

        public ActionResult property_list()
        {
            SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
            con.Open();
            SqlCommand cmd = new SqlCommand("Select P.id, P.title, P.description, P.price, P.contact, P.location, c.category, P.bathroom, P.bedroom, P.sqft, P.uploadedBy from tbl_postadds P, tbl_category c Where P.catagory = c.id", con);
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
                    Category = dr["category"].ToString(),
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
        [HttpPost]
        public ActionResult search(String search)
        {
            SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
            con.Open();
            SqlCommand cmd = new SqlCommand("Select P.id, P.title, P.description, P.price, P.contact, P.location, c.category, P.bathroom, P.bedroom, P.sqft, P.uploadedBy from tbl_postadds P, tbl_category c Where P.catagory = c.id and P.title like '%" + search + "%'", con);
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
                    Category = dr["category"].ToString(),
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

        public ActionResult property_agent()
        {

            SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from tbl_agentsignup where status = 'active' ", con);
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
        public ActionResult testimonial()
        {
            return View();
        }
        public ActionResult ContactIndex()
        {
            SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from tbl_contact ", con);
            List<testcontact> L = new List<testcontact>();
            testcontact ms = new testcontact();
            SqlDataReader drr = cmd.ExecuteReader();
            while (drr.Read())
            {
                L.Add(new testcontact
                {
                    id = Convert.ToInt32(drr["id"]),
                    name = drr["name"].ToString(),
                    email = drr["email"].ToString(),
                    Subject = drr["name"].ToString(),
                    Message = drr["message"].ToString(),

                });
            }

            TempData["A"] = L;
            return View();
        }


        [HttpPost]
        public ActionResult contact(testcontact abc)
        {
            try
            {
                SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
                con.Open();
                SqlCommand cmd = new SqlCommand("insert into tbl_contact (name,email,subject,message) values ('" + abc.name + "','" + abc.email + "','" + abc.Subject + "','" + abc.Message + "')", con);

                cmd.ExecuteNonQuery();


                // Send confirmation email
                SendConfirmationEmail(abc.email);

                TempData["Success"] = "Your message has been submitted successfully!";

                return RedirectToAction("contact");

            }
            catch
            {
                return View();
            }
        }
        public ActionResult ContactDelete(string id)
        {
            SqlConnection conn = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech");
            conn.Open();
            SqlCommand com = new SqlCommand("Select * from tbl_contact where id ='" + id + "'", conn);
            SqlDataReader sdr = com.ExecuteReader();
            testcontact fM = new testcontact(); ;
            if (sdr.Read())
            {
                fM = new testcontact();
                fM.name = Convert.ToString(sdr["name"]);
                fM.email = Convert.ToString(sdr["email"]);
                fM.Subject = Convert.ToString(sdr["subject"]);
                fM.Message = Convert.ToString(sdr["message"]);


                return View(fM);

            }
            conn.Close();

            return View(fM);



        }
        [HttpPost]
        public ActionResult ContactDelete(int id)
        {
            try
            {
                SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech");
                con.Open();
                SqlCommand com = new SqlCommand("Delete from tbl_contact where id = '" + id + "'", con);
                SqlCommand com2 = new SqlCommand("Select * from tbl_contact where id = '" + id + "'", con);
                SqlDataReader sdr = com2.ExecuteReader();

                sdr.Close();

                com2.ExecuteNonQuery();
                return RedirectToAction("ContactIndex");
            }
            catch
            {


                return View();
            }
        }

        private void SendConfirmationEmail(string to)
            {
                string subject = "Application Received - Star Security Service";
                string body = "abc";

                MailMessage message = new MailMessage("mubasilali112@gmail.com", to, subject, body);
                message.IsBodyHtml = true;

                SmtpClient client = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new NetworkCredential("mubasilali112@gmail.com", "emlvnrawexzqutaa"),
                    EnableSsl = true
                };
                client.Send(message);
            }

        
        // POST: User/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: User/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: User/Edit/5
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

        // GET: User/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: User/Delete/5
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

        // GET: Mortgage
        public ActionResult MIndex()
        {
            return View(new MortgageModel());
        }

        // POST: Mortgage/Calculate
        [HttpPost]
        public ActionResult MIndex(MortgageModel model)
        {

            if (ModelState.IsValid)
            {
                model.CalculateMonthlyPayment();
                return View("MIndex", model);
            }
            return View("MIndex", model);
        }


        public ActionResult Proper_list_details(int id)
        {

            // Initialize the connection and query
            SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
            con.Open();

            // Use a parameterized query to prevent SQL injection
            SqlCommand cmd = new SqlCommand("SELECT P.id, P.title, P.description, P.price, P.contact, P.location, c.category, P.bathroom, P.bedroom, P.sqft, P.uploadedBy FROM tbl_postadds P, tbl_category c WHERE P.catagory = c.id AND P.id = @id", con);
            cmd.Parameters.AddWithValue("@id", id);

            SqlDataReader sdr = cmd.ExecuteReader();

            // Create an instance of CombinedViewModel
            CombinedViewModel viewModel = new CombinedViewModel();

            // Create an instance of mdl_postadd and populate it with data from the database
            mdl_postadd fM = new mdl_postadd();
            if (sdr.Read())
            {
                fM.Title = Convert.ToString(sdr["title"]);
                fM.Description = Convert.ToString(sdr["description"]);
                fM.Price = Convert.ToString(sdr["price"]);
                fM.Contact = Convert.ToString(sdr["contact"]);
                fM.Location = Convert.ToString(sdr["location"]);
                fM.Category = Convert.ToString(sdr["category"]);
                fM.Bedroom = Convert.ToInt32(sdr["bedroom"]);
                fM.Bathroom = Convert.ToInt32(sdr["bathroom"]);
                fM.Sqft = Convert.ToInt32(sdr["sqft"]);
                fM.UploadedBy = Convert.ToString(sdr["uploadedBy"]);
            }

            // Assign the mdl_postadd object to the CombinedViewModel
            viewModel.PostAddModel = fM;

            // Optionally, you can populate the MortgageModel if needed
            // For now, let's create an empty MortgageModel
            viewModel.MortgageModel = new MortgageModel();

            // Return the view with the CombinedViewModel
            return View(viewModel);
        }

    }



}