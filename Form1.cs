using System.Diagnostics.Eventing.Reader;

namespace MY_PROFECT
{
    public partial class Form1 : Form
    {
        public string? Value { get; set; }
        public string?Firstnumber { get; set; }
        public string?Sign {  get; set; } 
        public string?Secondnumber { get; set; }
        public double Result { get; set; }
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btn_num1_Click(object sender, EventArgs e)
        {
             if (Sign == null)
            {
                Firstnumber += "1";
                lbl_display.Text = Firstnumber;
            }
           
            else
            {
                Secondnumber += "1";
                lbl_display.Text = Secondnumber;
            }
        }

        private void btn_num2_Click(object sender, EventArgs e)
        {
         

           if (Sign == null)
            {
                Firstnumber += "2";
                lbl_display.Text = Firstnumber;
            }
            else
            {
                Secondnumber += "2";
                lbl_display.Text = Secondnumber;
            }
        }

        private void btn_num3_Click(object sender, EventArgs e)
        {
            if (Sign == null)
            {
                Firstnumber += "3";
                lbl_display.Text = Firstnumber;
            }
            else
            {
                Secondnumber += "3";
                lbl_display.Text = Secondnumber;
            }
        }

        private void btn_num4_Click(object sender, EventArgs e)
        {

            if (Sign == null)
            {
                Firstnumber += "4";
                lbl_display.Text = Firstnumber;
            }
            else
            {
                Secondnumber += "4";
                lbl_display.Text = Secondnumber;
            }
        }

        private void btn_num5_Click(object sender, EventArgs e)
        {
            if (Sign == null)
            {
                Firstnumber += "5";
                lbl_display.Text = Firstnumber;
            }
            else
            {
                Secondnumber += "5";
                lbl_display.Text = Secondnumber;
            }
        }
        
        private void btn_num6_Click(object sender, EventArgs e)
        {
            if (Sign == null)
            {
                Firstnumber += "6";
                lbl_display.Text = Firstnumber;
            }
            else
            {
                Secondnumber += "6";
                lbl_display.Text = Secondnumber;
            }
        }

        private void btn_num7_Click(object sender, EventArgs e)
        {
            if (Sign == null)
            {
                Firstnumber += "7";
                lbl_display.Text = Firstnumber;
            }
            else
            {
                Secondnumber += "7";
                lbl_display.Text = Secondnumber;
            }
        }

        private void btn_num8_Click(object sender, EventArgs e)
        {
            if (Sign == null)
            {
                Firstnumber += "8";
                lbl_display.Text = Firstnumber;
            }
            else
            {
                Secondnumber += "8";
                lbl_display.Text = Secondnumber;
            }
        }

        private void btn_num9_Click(object sender, EventArgs e)
        {
            if (Sign == null)
            {
                Firstnumber += "9";
                lbl_display.Text = Firstnumber;
            }
            else
            {
                Secondnumber += "9";
                lbl_display.Text = Secondnumber;
            }
        }

        private void btn_num0_Click(object sender, EventArgs e)
        {
            if (Sign == null)
            {
                Firstnumber += "0";
                lbl_display.Text = Firstnumber;
            }
            else
            {
                Secondnumber += "0";        
                lbl_display.Text = Secondnumber;
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            Value = "0";
            lbl_display.Text = Value;
        }

        private void button24_Click(object sender, EventArgs e)
        {
            Value = "0";
            lbl_display.Text = Value;
        }

        private void button14_Click(object sender, EventArgs e)
        {
            Sign = "-";
            
        }

        private void button21_Click(object sender, EventArgs e)
        {
            Sign = "+";
            
            
        }

        private void button20_Click(object sender, EventArgs e)
        {
            Sign = "/";
        }

        private void button19_Click(object sender, EventArgs e)
        {
            Sign = "*";
           
        }

        private void button23_Click(object sender, EventArgs e)
        {
            Sign = "^";
            
        }

        private void btn_sign_equal_to_Click(object sender, EventArgs e)
        {
           switch (Sign)
           {
                case "+":
                    {
                        
                        Result = double.Parse(Firstnumber) + double.Parse( Secondnumber);
                        lbl_display.Text = Result.ToString();
                        
                        break;
                    }
                    case "-":
                    {
                        Result = double.Parse(Firstnumber) - double.Parse(Secondnumber);
                        lbl_display.Text = Result.ToString();
                        break;
                    }
                case "/":
                    {
                        Result = double.Parse(Firstnumber) / double.Parse(Secondnumber);
                        lbl_display.Text = Result.ToString();
                        break;
                    }
                case "*":
                    {
                        Result = double.Parse(Firstnumber) * double.Parse(Secondnumber);
                        lbl_display.Text = Result.ToString();
                        break;
                    }
                    case "^":
                    {
                        Result = Math.Pow(double.Parse(Firstnumber), double.Parse(Secondnumber));
                        lbl_display.Text =Result.ToString();
                        break;
                    }
           }
            Firstnumber = Result.ToString();
            Secondnumber = "";
            
        }

        private void button22_Click(object sender, EventArgs e)
        {
            Value = "";
            lbl_display.Text = Value;
        }

        private void button18_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Value =  lbl_display.Text + ".";
            lbl_display.Text = Value;
        }
    }
}
