using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1
{
    public partial class WebForm4 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var students = new List<Student>
        {
            new Student { Name = "Dilip", Age = 20 },
            new Student { Name = "Manish", Age = 22 }
        };
                gvStudents.DataSource = students;
                gvStudents.DataBind();
            }
        }

        public class Student
        {
            public string Name { get; set; }
            public int Age { get; set; }
        }

    }
}