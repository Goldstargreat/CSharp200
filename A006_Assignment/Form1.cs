using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A006_Assignment
{
	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
		}

		private void button1_Click(object sender, EventArgs e)
		{
			int a = 10;      // 단순 대입: a에 10을 저장합니다.
			string result = "a = 10      → a = " + a + "\n";

			a += 5;          // a = a + 5
			result += "a += 5      → a = " + a + "\n";

			a -= 3;          // a = a - 3
			result += "a -= 3      → a = " + a + "\n";

			a *= 2;          // a = a * 2
			result += "a *= 2      → a = " + a + "\n";

			a /= 4;          // a = a / 4 (정수 나눗셈이라 소수점은 버려집니다)
			result += "a /= 4      → a = " + a + "\n";

			a %= 4;          // a = a % 4 (나머지)
			result += "a %= 4      → a = " + a + "\n";

			// ── double: 실수형도 같은 대입 연산자를 쓸 수 있습니다 ──
			double d = 10.0; // 단순 대입
			result += "\nd = 10.0    → d = " + d + "\n";

			d += 2.5;        // d = d + 2.5
			result += "d += 2.5    → d = " + d + "\n";

			d -= 1.5;        // d = d - 1.5
			result += "d -= 1.5    → d = " + d + "\n";

			d *= 3;          // d = d * 3
			result += "d *= 3      → d = " + d + "\n";

			d /= 4;          // d = d / 4 (실수 나눗셈이라 소수점이 남습니다)
			result += "d /= 4      → d = " + d + "\n";

			d %= 2;          // d = d % 2 (실수에도 나머지 연산이 됩니다)
			result += "d %= 2      → d = " + d + "\n";

			// int와 double의 나눗셈 차이 비교
			int i = 10;
			double j = 10;
			i /= 4;
			j /= 4;
			result += "10 /= 4 → int: " + i + ", double: " + j + "\n\n";

			int x, y, z;
			x = y = z = 7;   // 연쇄 대입: 오른쪽부터 차례로 대입됩니다.
			result += "x = y = z = 7 → x=" + x + ", y=" + y + ", z=" + z + "\n";

			string s = "Hello";
			s += " World";   // 문자열에도 += 를 쓸 수 있습니다.
			result += "s += \" World\" → s = " + s;

			// 콘솔 대신 레이블에 결과를 보여 줍니다.
			label1.Text = result;
		}
	}
}
