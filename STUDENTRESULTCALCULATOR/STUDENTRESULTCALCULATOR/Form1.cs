using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STUDENTRESULTCALCULATOR
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BTNCALCULATE_Click(object sender, EventArgs e)
        {
            //creating variables

            string studentname;
            double programming, database, networking;
            //reading names

            studentname = txtstudentname.Text.Trim();
            if (studentname == "")
            {

                MessageBox.Show("please insert the full name");
                return;
            }

            if (studentname.Any(char.IsDigit))
            {
                MessageBox.Show("Name cannot contain numbers.");
                return;
            }
            if (studentname[0] < 'A' || studentname[0] > 'Z')
            {
                MessageBox.Show("Name must start with a capital letter (A-Z).");
                return;
            }
            if (studentname.Length < 3)
            {
                MessageBox.Show("Name must have at least 3 characters.");
                return;
            }
            try
            {

                programming = double.Parse(txtprogramming.Text);
                database = double.Parse(txtdatabase.Text);
                networking = double.Parse(txtnetworking.Text);
                //checking validation marks
                if (!validateMarks(programming, database, networking))
                {
                    MessageBox.Show("please ha udhaxeeyo 0-100");
                    return;
                }
                double sums = sum(programming, database, networking);
                lbltotal.Text = sums.ToString();
                //double averages=average(programming,database,networking);
                double avg = averagess(sums);
                lblaverage.Text = avg.ToString("F2");
                //calculate grade
                string grade = grades(avg);
                lblgrade.Text = grade;
                string status = resultStatus(avg);
                lblresult.Text = status;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                MessageBox.Show("marks waxa loo ogolyhy double oo kaliya");

            }
        }

        //creating methods
        //Validation method= checking (marks >0<100)
        public bool validateMarks(double p, double d, double n)
        {
            //making decicion
            if (p < 0 || p > 100 && d < 0 || d > 100 && n < 0 || n > 100)
            {
                return false;
            }
            return true;
        }

        public double sum(double p, double d, double n)
        {
            //Create local variable to store sum
            double sum = p + d + n;
            return sum;
        }
        //Createfunction to calculate average
        //public double average(double p, double d, double n) { 
        //    double total= p + d + n;
        //    double average = total/3;
        //    return average;
        //}
        public double averagess(double total)
        {

            double average = total / 3.0;
            return average;
        }
        //calculate the grade
        public string grades(double grades)
        {
            if (grades >= 90)
            {
                return "A";
            }
            else if (grades >= 50)
            {
                return "Pass";
            }
            else
                return "Fail";

        }
        public string resultStatus(double avg)
        {
            if (avg >= 50)
                return "Pass";
            else
                return "Fail";
        }

    }
    }

