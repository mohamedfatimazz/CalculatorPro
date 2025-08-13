using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace WindowsFormsApp2
{
    public partial class Calculator : Form
    {
        double num1=0,num2=0, Total;
       
        string prosess="",Records;
        public Calculator()
        {   
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        bool ReadValuo()
        {
            if (Result1.Text!=string.Empty&prosess=="")
            {
                num1 = Convert.ToDouble(Result1.Text);
                
                Result1.Text = "";


                return true;
            }
          
                return false;
               
            
            
        }
        bool ReadValuo2 ()
        {
            if (Result1.Text!=string.Empty && prosess != "")
            {

            
            num2 = Convert.ToDouble(Result1.Text);
           
                Result1.Text = "";
                if (num2<0)
                {
                    TextBoxResult.Text += "("+num2+")";
                }
                else
                {
                    TextBoxResult.Text +=   num2  ;
                }
                return true;
               
            }
            return false;
        }
        private void ProsessSwitch()
        {
            if (ReadValuo2())
            {


               
                switch (prosess)
                {
                    case "+":
                        Total = num1 + num2;
                        prosess = "";
                        Result1.Text += Total;


                        break;
                    case "-":
                        Total = num1 - num2;
                        prosess = "";
                        Result1.Text += Total;
                        break;
                    case "*":
                        Total = num1 * num2;
                        prosess = "";
                        Result1.Text += Total;
                        break;
                    case "/":
                        
                        
                            if (num2 != 0)
                            {
                                Total = num1 / num2;
                            prosess = "";
                            Result1.Text += Total;
                        }
                            else
                            {
                                Result1.Text = "Cannot divide by zero";
                            }

                        
                      
                        break;




                }
                num2 = 0;
                num1 = Total;
                Records +="\n"+ TextBoxResult.Text + "=" + Total;
                
            }
        }
          
        private void Num2_Click(object sender, EventArgs e)
        {
            if (Result1.Text=="0")
            {
                Result1.Text = "";
            }
            Result1.Text += 2;

        }

        private void Num3_Click(object sender, EventArgs e)
        {
            if (Result1.Text == "0")
            {
                Result1.Text = "";
            }
            Result1.Text += 3;

        }

        private void Num4_Click(object sender, EventArgs e)
        {
            if (Result1.Text == "0")
            {
                Result1.Text = "";
            }
            Result1.Text += 4;
        }

        private void Num5_Click(object sender, EventArgs e)
        {
            if (Result1.Text == "0")
            {
                Result1.Text = "";
            }
            Result1.Text += 5;
        }

        private void Num6_Click(object sender, EventArgs e)
        {
            if (Result1.Text == "0")
            {
                Result1.Text = "";
            }

            Result1.Text += 6;
        }

        private void Num7_Click(object sender, EventArgs e)
        {
            if (Result1.Text == "0")
            {
                Result1.Text = "";
            }
            Result1.Text += 7;
        }

        private void Num8_Click(object sender, EventArgs e)
        {
            if (Result1.Text == "0")
            {
                Result1.Text = "";
            }
            Result1.Text += 8;
        }

        private void Num9_Click(object sender, EventArgs e)
        {
            if (Result1.Text == "0")
            {
                Result1.Text = "";
            }
            Result1.Text += 9;
        }

        private void Num0_Click(object sender, EventArgs e)
        {
            if (Result1.Text == "0")
            {
                Result1.Text = "";
            }
            Result1.Text += 0;
        }

        private void plus_Click(object sender, EventArgs e)
        {
            if (prosess=="")
            {
                if (ReadValuo())
                {
                    prosess = "+";
                    TextBoxResult.Text = "";
                    TextBoxResult.Text += num1 + prosess;
                    Result1.Text = "";


                }
            }
        
            else
            {
                ProsessSwitch();
                prosess = "+";
                TextBoxResult.Text = "";
                TextBoxResult.Text += num1 + prosess;
                Result1.Text = "";
            }

        }

        private void Minus_Click(object sender, EventArgs e)
        {
            if (prosess == "")
            {


                if (ReadValuo())
                {
                    prosess = "-";
                    TextBoxResult.Text = "";
                    TextBoxResult.Text += num1 + prosess;
                    Result1.Text = "";
                }
            }
            else
            {
                ProsessSwitch();
                prosess = "-";
                TextBoxResult.Text = "";
                TextBoxResult.Text += num1 + prosess;
                Result1.Text = "";
            }
        }

        private void Beating_Click(object sender, EventArgs e)
        {
            if (prosess == "")
            {

                if (ReadValuo())
                {
                    prosess = "*";
                    TextBoxResult.Text = "";
                    TextBoxResult.Text += num1 + prosess;
                    Result1.Text = "";
                }
            }
            else
            {
                ProsessSwitch();
                prosess = "*";
                TextBoxResult.Text = "";
                TextBoxResult.Text += num1 + prosess;
                Result1.Text = "";
            }

            }

        private void Portion_Click(object sender, EventArgs e)
        {
            if (prosess == "")
            {

                if (ReadValuo())
                {
                    prosess = "/";
                    TextBoxResult.Text = "";
                    TextBoxResult.Text += num1 + prosess;
                    Result1.Text = "";
                }
            }
            else
            {
                ProsessSwitch();
                prosess = "/";
                TextBoxResult.Text = "";
                TextBoxResult.Text += num1 + prosess;
                Result1.Text = "";
            }
        }

        private void TextBoxResult_TextChanged(object sender, EventArgs e)
        {

        }

        private void ProssesReslue_TextChanged(object sender, EventArgs e)
        {
           
           
        }

        private void button_CE_Click(object sender, EventArgs e)
        {
            TextBoxResult.Text = Result1.Text = "";
            num1 = num2 = Total = 0; ;
              
        }

        private void button000_Click(object sender, EventArgs e)
        {
            
            double valuo,va=-1;
            if (Result1.Text!=string.Empty)
            {
                valuo = Convert.ToDouble(Result1.Text);
                Result1.Text = "";

                valuo = va * (valuo);
                Result1.Text += valuo;
            }
            
           
           
        }

        private void Equals_Click(object sender, EventArgs e)
        {
            ProsessSwitch();
        }

        private void button_C_Click(object sender, EventArgs e)
        {
            Result1.Text = "";
        }

        private void Record_Click(object sender, EventArgs e)
        {
            if (ProssesReslue.Visible == false)
            {
                ProssesReslue.Visible=true;
                ProssesReslue.Text += Records;
            }
            else
            {
                ProssesReslue.Visible=false;
                ProssesReslue.Text ="";
            }
           
            

        }

        private void Calculator_Resize(object sender, EventArgs e)
        {
            this.Size = new Size(305,478);
        }

        private void Calculator_Move(object sender, EventArgs e)
        {
            this.Size = new Size(305, 478);
           
        }

        private void button16_Click(object sender, EventArgs e)
        {
            Result1.Text += ".";
        }

        private void Result1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (Result1.Text == "0")
            {
                Result1.Text = "";
            }
            Result1.Text += 1;
        }
    }
}
