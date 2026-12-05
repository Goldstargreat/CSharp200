using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A004_Variable
{
	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
		}

		private void button1_Click(object sender, EventArgs e)
		{
			string name;     // 이름: 문자열
			int age;         // 나이: 정수
			double height;   // 키: 실수

			name = textBox1.Text;

			// 나이와 키는 숫자로 바꿀 수 있는지 확인합니다.
			if (!int.TryParse(textBox2.Text, out age))
			{
				MessageBox.Show("나이는 정수로 입력하세요.");
				return;
			}
			if (!double.TryParse(textBox3.Text, out height))
			{
				MessageBox.Show("키는 숫자로 입력하세요.");
				return;
			}

			label4.Text = "이름: " + name + "\n"
						+ "나이: " + age + "세\n"
						+ "키: " + height + "cm";
		}
	}
}
