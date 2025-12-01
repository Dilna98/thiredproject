using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace thiredproject
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Unnamed2_Click(object sender, EventArgs e)
        {
            //string str1 = "hello";
            //string str2 = "world";
            //string result = string.Concat(str1, str2);
            //txtString1.Text = result;
            //concatenation
            //string str1 = "hhhh";
            //string str2 = "eeee";
            //string result = string.Concat(str1, str2);
            //txtString1.Text = result;



            //string sentence = "aaaa bb cc";
            //string searchTerm = "bb";
            //bool contains = sentence.Contains(searchTerm);
            //txtString1.Text = contains.ToString();



            //string a = "ddshgfb";
            //string b = "sh";
            //bool contains = a.Contains(b);
            //txtString1.Text = contains.ToString();



            //string str1 = "hii";
            //string str2 = "hii";
            //bool areEqual = str1.Equals(str2, StringComparison.Ordinal);
            //txtString1.Text = areEqual.ToString();

            //string a = "ddd";
            //string b = "cccccccc";
            //bool areEqual = a.Equals(b,StringComparison.Ordinal);
            //txtString1.Text = areEqual.ToString();

            //string a = "good morning";
            //string ina = a.Insert(5, "day");
            //txtString1.Text = ina.ToString();

            //string a = "hhhh";
            //string b = a.Insert(2, "wwww");
            //txtString1.Text = b.ToString();

            //string a = "good";
            //string r = a.Replace("good", "gd");
            //txtString1.Text = r.ToString();


            //string a = "ddd";
            //string b = a.Replace("ddd", "ss");
            //txtString1.Text = b.ToString();


            //string a = "     hiifriends";
            //string r = a.Trim();
            //txtString1.Text = r;

            string a = "hiii";
            string r = a.Substring(2);
            txtString1.Text = r;

        }
    }
}