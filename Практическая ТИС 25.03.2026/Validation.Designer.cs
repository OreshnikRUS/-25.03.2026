namespace Практическая_ТИС_25._03._2026
{
    partial class Validation
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.buttonGetTheDataClick = new System.Windows.Forms.Button();
            this.buttonSendTheTestResultClick = new System.Windows.Forms.Button();
            this.textBoxTestResult = new System.Windows.Forms.TextBox();
            this.textBoxData = new System.Windows.Forms.TextBox();
            this.textBoxResult = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // buttonGetTheDataClick
            // 
            this.buttonGetTheDataClick.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonGetTheDataClick.Location = new System.Drawing.Point(78, 122);
            this.buttonGetTheDataClick.Name = "buttonGetTheDataClick";
            this.buttonGetTheDataClick.Size = new System.Drawing.Size(168, 30);
            this.buttonGetTheDataClick.TabIndex = 0;
            this.buttonGetTheDataClick.Text = "Получить данные";
            this.buttonGetTheDataClick.UseVisualStyleBackColor = true;
            // 
            // buttonSendTheTestResultClick
            // 
            this.buttonSendTheTestResultClick.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonSendTheTestResultClick.Location = new System.Drawing.Point(78, 210);
            this.buttonSendTheTestResultClick.Name = "buttonSendTheTestResultClick";
            this.buttonSendTheTestResultClick.Size = new System.Drawing.Size(168, 53);
            this.buttonSendTheTestResultClick.TabIndex = 1;
            this.buttonSendTheTestResultClick.Text = "Отправить результат теста";
            this.buttonSendTheTestResultClick.UseVisualStyleBackColor = true;
            // 
            // textBoxTestResult
            // 
            this.textBoxTestResult.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxTestResult.Location = new System.Drawing.Point(313, 234);
            this.textBoxTestResult.Name = "textBoxTestResult";
            this.textBoxTestResult.Size = new System.Drawing.Size(193, 29);
            this.textBoxTestResult.TabIndex = 2;
            // 
            // textBoxData
            // 
            this.textBoxData.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxData.Location = new System.Drawing.Point(313, 122);
            this.textBoxData.Name = "textBoxData";
            this.textBoxData.Size = new System.Drawing.Size(193, 29);
            this.textBoxData.TabIndex = 3;
            // 
            // textBoxResult
            // 
            this.textBoxResult.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxResult.Location = new System.Drawing.Point(78, 330);
            this.textBoxResult.Name = "textBoxResult";
            this.textBoxResult.Size = new System.Drawing.Size(168, 29);
            this.textBoxResult.TabIndex = 4;
            // 
            // Validation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textBoxResult);
            this.Controls.Add(this.textBoxData);
            this.Controls.Add(this.textBoxTestResult);
            this.Controls.Add(this.buttonSendTheTestResultClick);
            this.Controls.Add(this.buttonGetTheDataClick);
            this.Name = "Validation";
            this.Text = "Validation";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonGetTheDataClick;
        private System.Windows.Forms.Button buttonSendTheTestResultClick;
        private System.Windows.Forms.TextBox textBoxTestResult;
        private System.Windows.Forms.TextBox textBoxData;
        private System.Windows.Forms.TextBox textBoxResult;
    }
}