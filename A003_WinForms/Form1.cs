using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A003_WinForms
{
	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
		}

		private void label1_Click(object sender, EventArgs e)
		{

		}

		private void label2_Click(object sender, EventArgs e)
		{

		}

		private void label3_Click(object sender, EventArgs e)
		{

		}

		private void textBox1_TextChanged(object sender, EventArgs e)
		{

		}

		private void button1_Click(object sender, EventArgs e)
		{
			string name = textBox1.Text;   // 이름을 입력받습니다.
			label3.Text = "안녕하세요, ";
			label3.Text = label3.Text + name;
			label3.Text = label3.Text + "님!";
		}

		private void Form1_Load(object sender, EventArgs e)
		{
			label1.Text = "Hello ";
			label1.Text = label1.Text + "World!";
		}
	}
}
