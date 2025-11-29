namespace 도서관리시스템
{
    // ⭐ public partial class MainForm이 System.Windows.Forms.Form을 상속받도록 명확히 합니다.
    public partial class MainForm : System.Windows.Forms.Form
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // =========================================================================
        // ⭐ 오류를 유발하는 Dispose 메서드를 주석 처리했습니다.
        // =========================================================================
        /*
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
        */
        // =========================================================================

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            // ⭐ 이 영역에 디자인 뷰에서 배치하신 컨트롤의 초기화 코드가 있습니다.
            //    (원래 파일의 InitializeComponent() 내부 코드를 복원해야 합니다.)
        }

        #endregion

        // =========================================================================
        // ⭐ 컨트롤 선언부 (MainForm.cs에서 사용하는 모든 컨트롤)
        // =========================================================================

        // 데이터 연결
        private System.Windows.Forms.BindingSource bookBindingSource;

        // 중앙 도서 목록
        private System.Windows.Forms.DataGridView dgvBooks;

        // 상단 버튼 및 검색
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtSearch; // 검색어 입력 필드
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;

        // 하단 소장 정보 컨트롤
        private System.Windows.Forms.TextBox txtBookID;
        private System.Windows.Forms.TextBox txtCallNumber;
        private System.Windows.Forms.TextBox txtStorageLocation;
        private System.Windows.Forms.TextBox txtRegistrationNumber;
        private System.Windows.Forms.Button btnUpdateCollection;

        // 하단 예약 현황 컨트롤 (예시)
        private System.Windows.Forms.DataGridView dgvLoanStatus;
    }
}
