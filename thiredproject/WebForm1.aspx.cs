using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace thiredproject
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //int a;
            //a = Math.Max(10, 20);
            //TextBox1.Text = a.ToString();
            //a = Math.Min(20, 5);
            //TextBox1.Text = a.ToString();

            //double a;
            //a = Math.Sqrt(25);
            //TextBox1.Text = a.ToString();

            double a;
            a = Math.Abs(-58);
            TextBox1.Text = a.ToString();

            //double b;
            //b = Math.Round(2.35);
            //TextBox1.Text = b.ToString();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {

        }
    }
}