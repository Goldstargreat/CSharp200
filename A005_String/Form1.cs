using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A005_String
{
	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
		}

		private void button1_Click(object sender, EventArgs e)
		{
			string a = "hello";
			string b = "h";
			b = b + "ello";          // 문자열 연결: b는 "hello"가 됩니다.

			int x = 10;
			string c = b + "!" + "" + x;   // 정수 x는 자동으로 문자열 "10"으로 바뀝니다.

			// 콘솔 대신 레이블에 결과를 보여 줍니다.
			label1.Text = "a == b : " + (a == b) + "\n"   // 문자열은 내용이 같으면 True
						+ "b = " + b + "\n"
						+ "c = " + c;
		}

		private void Form1_Load(object sender, EventArgs e)
		{

		}
	}
}
