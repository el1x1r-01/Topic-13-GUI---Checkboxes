using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Topic_13_GUI___Checkboxes
{
    public partial class FormCheckboxDemo : Form
    {
        public FormCheckboxDemo()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (chkStarTrek.Checked && !chkStarWars.Checked)
            {
                lblResults.Text = "Results: \n You like only Star Trek!";
            }
            else if (chkStarWars.Checked && !chkStarTrek.Checked)
            {
                lblResults.Text = "Results: \n You like only Star Wars!";
            }
            else if (chkStarWars.Checked && chkStarTrek.Checked)
            {
                lblResults.Text = "Results: \n You are truly a person of culture.";
            }
            else if (!chkStarWars.Checked && !chkStarTrek.Checked)
            {
                lblResults.Text = "Results: \n You have much to learn.";
            }
        }
    }
}
