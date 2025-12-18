using EprojectWebApplication.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EprojectWebApplication.Controllers
{
    public class visitorController : Controller
    {
        public ActionResult Dashboard()
        {
            if (Session["abc"] == null)
            {
                return RedirectToAction("VisitorLogin");
            }
            else
            {
                return View();
            }

        }
        // GET: visitor
        public ActionResult Index()
        {
            SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from tbl_news ", con);
            List<mdl_news> L = new List<mdl_news>();
            mdl_news ms = new mdl_news();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                L.Add(new mdl_news
                {

                    Title = dr["title"].ToString(),
                    Description = dr["description"].ToString(),
                    id = Convert.ToInt32(dr["id"]),

                });;
            }
          
            TempData["A"] = L;
            return View();
        }

        // GET: visitor/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: visitor/Create
        public ActionResult News()
        {
            return View();
        }

        // POST: visitor/Create
        [HttpPost]
        public ActionResult News(mdl_news abc)
        {
            try
            {
                SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
                con.Open();
                SqlCommand cmd = new SqlCommand("insert into tbl_news (title,description) values ('" + abc.Title + "','" + abc.Description + "')", con);
                cmd.ExecuteNonQuery();

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }


        // GET: visitor/Edit/5
        public ActionResult Edit(int id)
        {
        SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech");
        con.Open();
        SqlCommand cmd = new SqlCommand("select * from tbl_news where id ='" + id + "' ", con);
        SqlDataReader sdr = cmd.ExecuteReader();
        mdl_news fM = new mdl_news();
        if (sdr.Read())
        {
                fM = new mdl_news();
                fM.Title = Convert.ToString(sdr["title"]);
                fM.Description = Convert.ToString(sdr["description"]);



            }
            return View(fM);
        }


    // POST: visitor/Edit/5
    [HttpPost]
    public ActionResult Edit(int id, mdl_news e)
    {
        try
        {
                SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
                con.Open();
                SqlCommand com = new SqlCommand("update tbl_news set  tilte='" + e.Title + "', description='" + e.Description + "' where id ='" + id + "'", con);

                com.ExecuteNonQuery();

                return RedirectToAction("Index");
        }
        catch
        {
            return View();
        }
    }

        // GET: visitor/Delete/5
        public ActionResult Delete(int id)
        {
            SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech");
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from tbl_news where id ='" + id + "' ", con);
            SqlDataReader sdr = cmd.ExecuteReader();
            mdl_news fM = new mdl_news();
            if (sdr.Read())
            {
                fM.Title = Convert.ToString(sdr["title"]);
                fM.Description = Convert.ToString(sdr["description"]);

                return View(fM);

            }
            return View(fM);
        }

        // POST: visitor/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech");
                con.Open();
                SqlCommand com = new SqlCommand("Delete from tbl_news where id = '" + id + "'", con);


                com.ExecuteNonQuery();

                return RedirectToAction("index");
            }
            catch
            {
                return View();
            }
        }

        public ActionResult FAQS()
        {
            return View();
        }
        [HttpPost]
        public ActionResult FAQS(mdl_FAQ abc)
        {
            try
            {
                SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
                con.Open();
                SqlCommand cmd = new SqlCommand("insert into tbl_FAQS (Question,Answer) values ('" + abc.Question + "','" + abc.Answer + "')", con);
                cmd.ExecuteNonQuery();

                return RedirectToAction("IndexFAQ");
            }
            catch
            {
                return View();
            }
        }

        public ActionResult IndexFAQ()
        {
            SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from tbl_FAQS ", con);
            List<mdl_FAQ> L = new List<mdl_FAQ>();
            mdl_news ms = new mdl_news();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                L.Add(new mdl_FAQ
                {

                    Question = dr["Question"].ToString(),
                    Answer = dr["Answer"].ToString(),
                    id = Convert.ToInt32(dr["id"]),

                }); ;
            }
            ViewData["B"] = L;
            return View();
        }

        public ActionResult FAQSEdit(int id)
        {
            SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech");
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from tbl_FAQS where id ='" + id + "' ", con);
            SqlDataReader sdr = cmd.ExecuteReader();
            mdl_FAQ fM = new mdl_FAQ();
            if (sdr.Read())
            {
                fM = new mdl_FAQ();
                fM.Question = Convert.ToString(sdr["Question"]);
                fM.Answer= Convert.ToString(sdr["Answer"]);



            }
            return View(fM);
        }


        [HttpPost]
        public ActionResult FAQSEdit(int id, mdl_FAQ e)
        {
            try
            {
                SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
                con.Open();
                SqlCommand com = new SqlCommand("update tbl_FAQS set  Question='" + e.Question + "', Answer='" + e.Answer + "' where id ='" + id + "'", con);

                com.ExecuteNonQuery();

                return RedirectToAction("IndexFAQ");
            }
            catch
            {
                return View();
            }
        }

        public ActionResult FAQSDelete(int id)
        {
            SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech");
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from tbl_FAQS where id ='" + id + "' ", con);
            SqlDataReader sdr = cmd.ExecuteReader();
            mdl_FAQ fM = new mdl_FAQ();
            if (sdr.Read())
            {
                fM.Question = Convert.ToString(sdr["Question"]);
                fM.Answer = Convert.ToString(sdr["Answer"]);

                return View(fM);

            }
            return View(fM);
        }

        // POST: visitor/Delete/5
        [HttpPost]
        public ActionResult FAQSDelete(int id, FormCollection collection)
        {
            try
            {
                SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech");
                con.Open();
                SqlCommand com = new SqlCommand("Delete from tbl_FAQS where id = '" + id + "'", con);


                com.ExecuteNonQuery();

                return RedirectToAction("IndexFAQ");
            }
            catch
            {
                return View();
            }
        }


        public ActionResult AboutUs()
        {
            return View();
        }

        // POST: visitor/Create
        [HttpPost]
        public ActionResult AboutUs(mdl_aboutus abc)
        {
            try
            {
                SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
                con.Open();
                SqlCommand cmd = new SqlCommand("insert into tbl_Aboutus (title,description) values ('" + abc.Title + "','" + abc.Description + "')", con);
                cmd.ExecuteNonQuery();

                return RedirectToAction("AboutUsIndex");
            }
            catch
            {
                return View();
            }
        }

        public ActionResult AboutUsIndex()
        {
            SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from tbl_AboutUs ", con);
            List<mdl_aboutus> L = new List<mdl_aboutus>();
            mdl_aboutus ms = new mdl_aboutus();
            SqlDataReader drr = cmd.ExecuteReader();
            while (drr.Read())
            {
                L.Add(new mdl_aboutus
                {
                    id = Convert.ToInt32(drr["id"]),
                    Title = drr["title"].ToString(),
                    Description = drr["description"].ToString(),
                   

                }); 
            }

            TempData["C"] = L;
            return View();
        }

        public ActionResult AboutUsEdit(int id)
        {
            SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech");
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from tbl_AboutUs where id ='" + id + "' ", con);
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


        [HttpPost]
        public ActionResult AboutUsEdit(int id, mdl_aboutus e)
        {
            try
            {
                SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
                con.Open();
                SqlCommand com = new SqlCommand("update tbl_AboutUs set  title='" + e.Title + "', description='" + e.Description + "' where id ='" + id + "'", con);

                com.ExecuteNonQuery();

                return RedirectToAction("AboutUsIndex");
            }
            catch
            {
                return View();
            }
        }
        public ActionResult AboutUsDelete(int id)
        {
            SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech");
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from tbl_AboutUs where id ='" + id + "' ", con);
            SqlDataReader sdr = cmd.ExecuteReader();
            mdl_aboutus fM = new mdl_aboutus();
            if (sdr.Read())
            {
                fM.Title = Convert.ToString(sdr["title"]);
                fM.Description = Convert.ToString(sdr["description"]);

                return View(fM);

            }
            return View(fM);
        }

        // POST: visitor/Delete/5
        [HttpPost]
        public ActionResult AboutUsDelete(int id, FormCollection collection)
        {
            try
            {
                SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech");
                con.Open();
                SqlCommand com = new SqlCommand("Delete from tbl_AboutUs where id = '" + id + "'", con);


                com.ExecuteNonQuery();

                return RedirectToAction("AboutUsindex");
            }
            catch
            {
                return View();
            }
        }


        public ActionResult VisitorSingup()
        {
            return View();
        }

        // POST: adminpanel/Create
        [HttpPost]
        public ActionResult VisitorSingup(mdl_visitorSignup abc)
        {
            try
            {
                SqlConnection con = new SqlConnection("server=.;initial catalog=adminsh;user=sa;password=aptech;");
                con.Open();
                SqlCommand cmd = new SqlCommand("insert into tbl_VisitorSingup (name,email,contact,password) values ('" + abc.Name + "','" + abc.Email + "','" + abc.Contact + "','" + abc.Password + "')", con);
                cmd.ExecuteNonQuery();

                return RedirectToAction("/");
            }
            catch
            {
                return View();
            }
        }
        public ActionResult Visitorlogin()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Visitorlogin(mdl_visitorSignup lg)
        {
            try
            {
                SqlConnection con = new SqlConnection("server=;initial catalog=adminsh;user=sa;password=aptech;");
                con.Open();
                SqlCommand cmd = new SqlCommand("select * from tbl_VisitorSingup where email='" + lg.Email + "' and password='" + lg.Password + "' ", con);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    Session["abc"] = lg.Email;
                    return RedirectToAction("Dashboard");
                }
                else
                {
                    return RedirectToAction("Visitorlogin");
                }
            }
            catch
            {
                return View();
            }
        }



    }
}
