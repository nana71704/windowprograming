using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 도서관리시스템
{
    public partial class LoginForm : Form
    {
        // LoginForm.Designer.cs에서 선언한 Button 객체 (btnLogin, btnInfo)가 
        // 자동으로 이 클래스에 연결되므로 여기에 재선언할 필요는 없습니다.

        public LoginForm()
        {
            InitializeComponent();

            // ⭐ 필요한 버튼 이벤트를 코드에서 연결합니다.
            // LoginForm.Designer.cs 파일에 Click 이벤트가 없거나, 중복으로 연결된 경우에 사용합니다.
            // this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
        }

        // ======================================================
        // ⭐ 핵심 로직: 로그인 버튼 클릭 이벤트 핸들러
        // ======================================================
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Designer.cs 파일의 TextBox 이름이 txtID와 txtPW인지 확인
            string id = txtID.Text;
            string pw = txtPW.Text;

            // ID/PW 확인 (현재 프로젝트에서 설정된 하드코딩 값)
            if (id == "admin" && pw == "1234")
            {
                // 1. 로그인 성공 메시지
                MessageBox.Show("로그인 성공!", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 2. 메인 폼 열기 및 현재 폼 숨기기
                MainForm mainForm = new MainForm();
                mainForm.Show();
                this.Hide();
            }
            else
            {
                // 3. 로그인 실패 처리
                MessageBox.Show("아이디 또는 비밀번호가 올바르지 않습니다.", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtID.Clear();
                txtPW.Clear();
                txtID.Focus(); // 다시 ID 입력 필드에 커서를 둠
            }
        }

        // ======================================================
        // ⭐ 불필요하거나 비어있는 이벤트 핸들러는 제거합니다.
        //    (Designer.cs 파일에 연결된 흔적이 있다면, 그 파일에서도 연결을 제거해야 합니다.)
        // ======================================================

        // private void txtID_TextChanged(object sender, EventArgs e) {} // ⬅️ Designer.cs에서 연결 끊기
        // private void label1_Click(object sender, EventArgs e) {} // ⬅️ Designer.cs에서 연결 끊기
    }
}
