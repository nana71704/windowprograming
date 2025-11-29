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
    public partial class AddEditBookForm : Form
    {
        // MainForm과 데이터를 주고받기 위한 Book 객체 속성
        public Book CurrentBook { get; set; }

        // 폼이 수정 모드인지 확인하는 플래그
        private bool IsEditMode = false;

        // ======================================================
        // 1. 도서 추가 모드 생성자 (기본)
        // ======================================================
        public AddEditBookForm()
        {
            InitializeComponent();

            // 새 Book 객체 준비
            CurrentBook = new Book();
            IsEditMode = false;

            // 공통 초기화 작업
            InitializeCommonControls();
        }

        // ======================================================
        // 2. 도서 수정 모드 생성자 (새로 추가)
        // ======================================================
        public AddEditBookForm(Book existingBook) : this()
        {
            // 기존 Book 객체를 CurrentBook에 연결 (MainForm의 List에도 반영됨)
            CurrentBook = existingBook;
            IsEditMode = true;

            // UI를 수정 모드로 변경
            this.Text = "도서 수정";
            btnSave.Text = "수정";

            // 기존 데이터를 UI에 로드
            LoadExistingBookData();
        }

        // ======================================================
        // 3. 공통 초기화 메서드 (콤보박스 등)
        // ======================================================
        private void InitializeCommonControls()
        {
            // 콤보박스 초기 데이터 설정 (예시)
            cmbMaterialType.Items.Add("단행본");
            cmbMaterialType.Items.Add("연속간행물");
            cmbMaterialType.SelectedIndex = 0; // 기본값 '단행본' 선택
        }

        // ======================================================
        // 4. 기존 데이터 로드 메서드 (수정 모드 시)
        // ======================================================
        private void LoadExistingBookData()
        {
            // ⭐ 이 컨트롤 이름들이 디자인 뷰의 이름과 정확히 일치해야 합니다.
            cmbMaterialType.SelectedItem = CurrentBook.MaterialType;
            txtTitle.Text = CurrentBook.Title;
            txtSummaryTitle.Text = CurrentBook.SummaryTitle;
            txtAuthor.Text = CurrentBook.Author;
            txtPublisher.Text = CurrentBook.Publisher;

            // 숫자/날짜 데이터 형식 변환 필요
            txtPublicationYear.Text = CurrentBook.PublicationYear.ToString();
            txtPageInfo.Text = CurrentBook.PageInfo;
            txtISBN.Text = CurrentBook.ISBN;
            txtPrice.Text = CurrentBook.Price.ToString();
            txtQuantity.Text = CurrentBook.Quantity.ToString();

            if (CurrentBook.RegistrationDate != default(DateTime))
            {
                dtpRegistrationDate.Value = CurrentBook.RegistrationDate;
            }
        }

        // ======================================================
        // 5. 저장 버튼 로직 (Save)
        // ======================================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            // 1. 필수 입력 필드 확인
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("도서명과 저자는 반드시 입력해야 합니다.", "입력 오류", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. UI 값을 CurrentBook 객체에 할당 (추가/수정 공통)
            CurrentBook.MaterialType = cmbMaterialType.SelectedItem.ToString();
            CurrentBook.Title = txtTitle.Text;
            CurrentBook.SummaryTitle = txtSummaryTitle.Text;
            CurrentBook.Author = txtAuthor.Text;
            CurrentBook.Publisher = txtPublisher.Text;
            CurrentBook.PageInfo = txtPageInfo.Text;
            CurrentBook.ISBN = txtISBN.Text;
            CurrentBook.RegistrationDate = dtpRegistrationDate.Value;

            // 숫자형 데이터 유효성 검사 및 할당
            if (int.TryParse(txtPublicationYear.Text, out int yearValue))
            {
                CurrentBook.PublicationYear = yearValue;
            }
            if (int.TryParse(txtPrice.Text, out int priceValue))
            {
                CurrentBook.Price = priceValue;
            }
            if (int.TryParse(txtQuantity.Text, out int quantityValue))
            {
                CurrentBook.Quantity = quantityValue;
            }
            else
            {
                MessageBox.Show("수량을 숫자로 입력해주세요.", "입력 오류");
                return;
            }

            // 3. 작업 완료를 MainForm에 알림
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // ======================================================
        // 6. 취소 버튼 로직
        // ======================================================
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void AddEditBookForm_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {

        }
    }
}