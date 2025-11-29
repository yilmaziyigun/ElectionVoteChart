using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace ElectionVoteChart
{
    public partial class FrmOyGiris : Form
    {
        public FrmOyGiris()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-9DQS8R7\MSSQLSERVER01;Initial Catalog=DbSecimProject;Integrated Security=True;");
        
        private void button1_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("insert into TBLILCE (ILCEAD,APARTI,BPARTI,CPARTI,DPARTI,EPARTI) values (@p1,@p2,@p3,@p4,@p5,@p6)", baglanti);
            komut.Parameters.AddWithValue("@p1", textİLCE.Text);
            komut.Parameters.AddWithValue("@p2", textBoxAPART.Text);
            komut.Parameters.AddWithValue("@p3", textBPART.Text);
            komut.Parameters.AddWithValue("@p4", textCPART.Text);
            komut.Parameters.AddWithValue("@p5", textDPART.Text);
            komut.Parameters.AddWithValue("@p6", textEPART.Text);
         komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("İlçe ve Oy Girişi Başarıyla Yapıldı");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Graphics grafik = new Graphics();
            grafik.Show();
        }
    }
}
