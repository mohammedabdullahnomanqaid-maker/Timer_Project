using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace My_Timer_Project
{
    public partial class FrmTimer : Form
    {
        public FrmTimer()
        {
            InitializeComponent();
        }

        string[] AddName = new string[20];
        int i;
        int j;
        int counter;
        int SelectTime = 0;

        private void timer1_Tick(object sender, EventArgs e)
        {
            TimeSpan TimeNum;
            counter++;
          lbTimer.Text =TimeSpan.FromSeconds(counter).ToString();
            if(cbTime.SelectedIndex!=-1)
            {
                TimeSpan.TryParse(cbTime.SelectedItem.ToString(), out TimeNum);
                SelectTime = (int)TimeNum.TotalSeconds;

            }
            int num1 = 0;
            int num2 = 0;

            if (Convert.ToInt32(tbMackTime.Text)!=0)
             num1 = (counter)% (Convert.ToInt32(tbMackTime.Text));
            if(SelectTime!=0)
             num2 = (counter) % (SelectTime);

            if (num1 ==0&&num2 ==0)
            { 
                if(j<i)
                {
                    Console.Beep();
                    lbTitle.Text ="Mr "+ AddName[j]+" Welcome ";
                    j++;
                }
                else
                {
                    lbTitle.Text = "                 Welcome";
                }
               
                 
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddName[i] = tbAddClient.Text;
            cmbAllMember.Items.Add(tbAddClient.Text);
            i++;
            tbAddClient.Text = "";
       
        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Enabled = true;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Enabled = false;

        }

        private void FrmTimer_Load(object sender, EventArgs e)
        {
            
        
        i = 0;
        j = 0;
        counter = 0;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            counter = 0;
            lbTimer.Text = TimeSpan.FromSeconds(counter).ToString();

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            for(int c=0;c<AddName.Length;c++)
            {
                AddName[c] = "";
               if(cmbAllMember.Items.Count>0)
                    cmbAllMember.Items.RemoveAt(0);

            }

            lbTimer.Text = "00:00:00";
            tbMackTime.Text = "0";
            lbTitle.Text = "                 Welcome";
            cbTime.SelectedIndex = -1;
            counter = 0;
            i = 0;
            j = 0;
            SelectTime = 0;
        }
    }
}
