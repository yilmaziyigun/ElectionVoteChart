using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ElectionVoteChart
{
    public partial class Graphics : Form
    {
        public Graphics()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-9DQS8R7\MSSQLSERVER01;Initial Catalog=DbSecimProject;Integrated Security=True;");

        private void Graphics_Load(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select ILCEAD,APARTI,BPARTI,CPARTI,DPARTI,EPARTI from TBLILCE", baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                comboBox1.Items.Add(dr[0]);
                
             }
            baglanti.Close();
            baglanti.Open();
            SqlCommand komut2 = new SqlCommand("select SUM(APARTI),SUM(BPARTI),SUM(CPARTI),SUM(DPARTI),SUM(EPARTI) from TBLILCE", baglanti);
            SqlDataReader dr2 = komut2.ExecuteReader();
            while (dr2.Read())
            {
              chart1.Series["Partiler"].Points.AddXY("A PARTİ", dr2[0]);
                chart1.Series["Partiler"].Points.AddXY("B PARTİ", dr2[1]);
                chart1.Series["Partiler"].Points.AddXY("C PARTİ", dr2[2]);
                chart1.Series["Partiler"].Points.AddXY("D PARTİ", dr2[3]);
                chart1.Series["Partiler"].Points.AddXY("E PARTİ", dr2[4]);
            }
            baglanti.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select APARTI,BPARTI,CPARTI,DPARTI,EPARTI from TBLILCE where ILCEAD=@p1", baglanti);
            komut.Parameters.AddWithValue("@p1", comboBox1.Text);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                progressBar1.Value = int.Parse(dr[0].ToString());
                progressBar2.Value = int.Parse(dr[1].ToString());
                progressBar3.Value = int.Parse(dr[2].ToString());
                progressBar4.Value = int.Parse(dr[3].ToString());
                progressBar5.Value = int.Parse(dr[4].ToString());
          label7.Text = dr[0].ToString();
                label8.Text = dr[1].ToString();
                label9.Text = dr[2].ToString();
                label10.Text = dr[3].ToString();
                label11.Text = dr[4].ToString();

            }
            baglanti.Close();
        }



        /* private void chart2_Click(object sender, EventArgs e)
         {

         }*/
    }
}
