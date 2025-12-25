using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Gerador
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
        List<int> lista = new List<int>();
        private void button1_Click(object sender, EventArgs e)
        {
            
            Random rand = new Random();
            int num = 0;
           

            for (int i = 0; i < 100; i++) 
            {
             
                num = rand.Next(1, 101);
                lista.Add(num);  
                textBox1.Text += num.ToString() + Environment.NewLine; 
            }
            buttoncalcular.Enabled = true;
            
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
           
            int total = 0;
            for (int i = 0; i < lista.Count - 1; i++)
            {
                total += lista.ElementAt(i);
                if (checkBoxmedia.Checked)
                {
                    label1.Text = (total / 100).ToString();
                }
                
            }
            if (checkBoxmaximo.Checked)
            {
                int max = 0;
                for (int i = 0; i < lista.Count - 1; i++)
                {
                    if (lista.ElementAt(i) > max)
                    {
                    max = lista.ElementAt(i);
                    label2.Text = (max).ToString();
                    }
                        
                }
            }
            
            if (checkBoxtotal.Checked)
            {
                
                label3.Text = total.ToString();
            }
            if (checkBoxcontar.Checked)
            {
                int contar = 0;
                int todoscontar = 0;
                int.TryParse(textBox2.Text, out contar);
                //contar = Convert.ToInt32(textBox2.text);



                contar = Convert.ToInt32(textBox2.Text);
                for (int i = 0; i < lista.Count - 1; i++)
                {
                    if (lista.ElementAt(i) == contar )
                    {
                        todoscontar++;

                    }
                    label4.Text = (todoscontar).ToString();
                }
            }
        } 


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void checkBoxmaximo_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void checktotal_CheckedChanged(object sender, EventArgs e)
        {
          
        }

        private void buttoncancelar_Click(object sender, EventArgs e)
        {
            lista.Clear ();
            textBox1.Clear();
            label1.Text = " " ;
            label2.Text = " ";
            label3.Text = " ";
            label4.Text = " ";
            checkBoxmedia.Checked = false ;
            checkBoxmaximo.Checked = false;
            checkBoxtotal.Checked = false;
            checkBoxcontar.Checked = false;
            textBox2.Clear();
            buttoncalcular.Enabled = false; 
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
