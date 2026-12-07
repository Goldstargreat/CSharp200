namespace A137_ScoreCalc
{
	partial class Form1
	{
		/// <summary>
		/// 필수 디자이너 변수입니다.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// 사용 중인 모든 리소스를 정리합니다.
		/// </summary>
		/// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form 디자이너에서 생성한 코드

		/// <summary>
		/// 디자이너 지원에 필요한 메서드입니다. 
		/// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
		/// </summary>
		private void InitializeComponent()
		{
			this.grpInput = new System.Windows.Forms.GroupBox();
			this.txtEng = new System.Windows.Forms.TextBox();
			this.txtMath = new System.Windows.Forms.TextBox();
			this.txtKor = new System.Windows.Forms.TextBox();
			this.lblEng = new System.Windows.Forms.Label();
			this.lblMath = new System.Windows.Forms.Label();
			this.lblKor = new System.Windows.Forms.Label();
			this.grpResult = new System.Windows.Forms.GroupBox();
			this.txtAvg = new System.Windows.Forms.TextBox();
			this.txtSum = new System.Windows.Forms.TextBox();
			this.lblAvg = new System.Windows.Forms.Label();
			this.lblSum = new System.Windows.Forms.Label();
			this.btnCalc = new System.Windows.Forms.Button();
			this.grpInput.SuspendLayout();
			this.grpResult.SuspendLayout();
			this.SuspendLayout();
			// 
			// grpInput
			// 
			this.grpInput.Controls.Add(this.txtEng);
			this.grpInput.Controls.Add(this.txtMath);
			this.grpInput.Controls.Add(this.txtKor);
			this.grpInput.Controls.Add(this.lblEng);
			this.grpInput.Controls.Add(this.lblMath);
			this.grpInput.Controls.Add(this.lblKor);
			this.grpInput.Location = new System.Drawing.Point(20, 20);
			this.grpInput.Name = "grpInput";
			this.grpInput.Size = new System.Drawing.Size(260, 212);
			this.grpInput.TabIndex = 0;
			this.grpInput.TabStop = false;
			this.grpInput.Text = "성적입력";
			// 
			// txtEng
			// 
			this.txtEng.Location = new System.Drawing.Point(135, 125);
			this.txtEng.Name = "txtEng";
			this.txtEng.Size = new System.Drawing.Size(100, 25);
			this.txtEng.TabIndex = 5;
			// 
			// txtMath
			// 
			this.txtMath.Location = new System.Drawing.Point(135, 77);
			this.txtMath.Name = "txtMath";
			this.txtMath.Size = new System.Drawing.Size(100, 25);
			this.txtMath.TabIndex = 4;
			// 
			// txtKor
			// 
			this.txtKor.Location = new System.Drawing.Point(135, 31);
			this.txtKor.Name = "txtKor";
			this.txtKor.Size = new System.Drawing.Size(100, 25);
			this.txtKor.TabIndex = 3;
			// 
			// lblEng
			// 
			this.lblEng.AutoSize = true;
			this.lblEng.Location = new System.Drawing.Point(21, 133);
			this.lblEng.Name = "lblEng";
			this.lblEng.Size = new System.Drawing.Size(36, 18);
			this.lblEng.TabIndex = 2;
			this.lblEng.Text = "영어";
			// 
			// lblMath
			// 
			this.lblMath.AutoSize = true;
			this.lblMath.Location = new System.Drawing.Point(21, 85);
			this.lblMath.Name = "lblMath";
			this.lblMath.Size = new System.Drawing.Size(36, 18);
			this.lblMath.TabIndex = 1;
			this.lblMath.Text = "수학";
			// 
			// lblKor
			// 
			this.lblKor.AutoSize = true;
			this.lblKor.Location = new System.Drawing.Point(21, 39);
			this.lblKor.Name = "lblKor";
			this.lblKor.Size = new System.Drawing.Size(36, 18);
			this.lblKor.TabIndex = 0;
			this.lblKor.Text = "국어";
			// 
			// grpResult
			// 
			this.grpResult.Controls.Add(this.txtAvg);
			this.grpResult.Controls.Add(this.txtSum);
			this.grpResult.Controls.Add(this.lblAvg);
			this.grpResult.Controls.Add(this.lblSum);
			this.grpResult.Location = new System.Drawing.Point(300, 20);
			this.grpResult.Name = "grpResult";
			this.grpResult.Size = new System.Drawing.Size(260, 212);
			this.grpResult.TabIndex = 1;
			this.grpResult.TabStop = false;
			this.grpResult.Text = "결과";
			// 
			// txtAvg
			// 
			this.txtAvg.Location = new System.Drawing.Point(135, 77);
			this.txtAvg.Name = "txtAvg";
			this.txtAvg.Size = new System.Drawing.Size(100, 25);
			this.txtAvg.TabIndex = 3;
			// 
			// txtSum
			// 
			this.txtSum.Location = new System.Drawing.Point(135, 31);
			this.txtSum.Name = "txtSum";
			this.txtSum.Size = new System.Drawing.Size(100, 25);
			this.txtSum.TabIndex = 2;
			// 
			// lblAvg
			// 
			this.lblAvg.AutoSize = true;
			this.lblAvg.Location = new System.Drawing.Point(21, 85);
			this.lblAvg.Name = "lblAvg";
			this.lblAvg.Size = new System.Drawing.Size(36, 18);
			this.lblAvg.TabIndex = 1;
			this.lblAvg.Text = "평균";
			// 
			// lblSum
			// 
			this.lblSum.AutoSize = true;
			this.lblSum.Location = new System.Drawing.Point(21, 39);
			this.lblSum.Name = "lblSum";
			this.lblSum.Size = new System.Drawing.Size(36, 18);
			this.lblSum.TabIndex = 0;
			this.lblSum.Text = "총점";
			// 
			// btnCalc
			// 
			this.btnCalc.Location = new System.Drawing.Point(20, 247);
			this.btnCalc.Name = "btnCalc";
			this.btnCalc.Size = new System.Drawing.Size(540, 35);
			this.btnCalc.TabIndex = 2;
			this.btnCalc.Text = "계산";
			this.btnCalc.UseVisualStyleBackColor = true;
			this.btnCalc.Click += new System.EventHandler(this.btnCalc_Click);
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(580, 301);
			this.Controls.Add(this.btnCalc);
			this.Controls.Add(this.grpResult);
			this.Controls.Add(this.grpInput);
			this.Font = new System.Drawing.Font("D2Coding", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.Name = "Form1";
			this.Text = "성적계산기";
			this.grpInput.ResumeLayout(false);
			this.grpInput.PerformLayout();
			this.grpResult.ResumeLayout(false);
			this.grpResult.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.GroupBox grpInput;
		private System.Windows.Forms.GroupBox grpResult;
		private System.Windows.Forms.TextBox txtEng;
		private System.Windows.Forms.TextBox txtMath;
		private System.Windows.Forms.TextBox txtKor;
		private System.Windows.Forms.Label lblEng;
		private System.Windows.Forms.Label lblMath;
		private System.Windows.Forms.Label lblKor;
		private System.Windows.Forms.TextBox txtAvg;
		private System.Windows.Forms.TextBox txtSum;
		private System.Windows.Forms.Label lblAvg;
		private System.Windows.Forms.Label lblSum;
		private System.Windows.Forms.Button btnCalc;
	}
}

