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
    public partial class MainForm : Form
    {
        // 도서 목록 리스트
        private List<Book> books = new List<Book>();

        // 대출/예약 목록 리스트
        private List<LoanStatus> loanStatuses = new List<LoanStatus>();

        public MainForm()
        {
            InitializeComponent();

            // 컨트롤이 생성된 후 실행되도록 Shown 이벤트에 연결
            this.Shown += MainForm_Shown;
        }

        // =========================================================================
        // 1. 메인 로직 시작점: Null 검사 및 이벤트 연결 (최종 안정화)
        // =========================================================================
        private void MainForm_Shown(object sender, EventArgs e)
        {
            // ⭐ 1. DataGridView 및 BindingSource Null 검사 및 수동 인스턴스화 (Final Fix)
            //    (Designer 파일의 구조적 오류를 우회하여 객체 존재를 보장합니다.)
            if (bookBindingSource == null)
            {
                bookBindingSource = new System.Windows.Forms.BindingSource(this.components);
            }
            if (loanBindingSource == null)
            {
                loanBindingSource = new System.Windows.Forms.BindingSource(this.components);
            }
            if (this.dgvBooks == null)
            {
                this.dgvBooks = new System.Windows.Forms.DataGridView();
            }
            if (this.dgvLoanStatus == null)
            {
                this.dgvLoanStatus = new System.Windows.Forms.DataGridView();
            }

            // ⭐ 2. 버튼 객체 Null 검사 및 수동 인스턴스화 (Final Fix - 버튼)
            if (this.btnSearch == null) this.btnSearch = new System.Windows.Forms.Button();
            if (this.btnReserve == null) this.btnReserve = new System.Windows.Forms.Button();
            if (this.btnReturn == null) this.btnReturn = new System.Windows.Forms.Button();
            if (this.btnCancelReserve == null) this.btnCancelReserve = new System.Windows.Forms.Button();
            if (this.btnUpdateCollection == null) this.btnUpdateCollection = new System.Windows.Forms.Button();
            if (this.btnAdd == null) this.btnAdd = new System.Windows.Forms.Button();
            if (this.btnEdit == null) this.btnEdit = new System.Windows.Forms.Button();
            if (this.btnDelete == null) this.btnDelete = new System.Windows.Forms.Button();


            // 3. 모든 컨트롤 이벤트 연결 (컨트롤이 생성된 후 실행되므로 이제 안전합니다.)
            this.dgvBooks.SelectionChanged += new EventHandler(dgvBooks_SelectionChanged);
            this.btnReserve.Click += new System.EventHandler(this.btnReserve_Click);
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            this.btnCancelReserve.Click += new System.EventHandler(this.btnCancelReserve_Click);
            this.btnUpdateCollection.Click += new System.EventHandler(this.btnUpdateCollection_Click);
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // 4. 초기 테스트 데이터 생성 및 로드
            LoadInitialData();
            LoadInitialLoanData();

            // 5. BindingSource에 데이터 연결 및 DataGridView에 표시
            bookBindingSource.DataSource = books;
            loanBindingSource.DataSource = loanStatuses;
        }

        private void LoadInitialData()
        {
            books.Clear();
            // PPT 예시 데이터 1
            books.Add(new Book
            {
                ID = 1,
                MaterialType = "단행본",
                Title = "역사의 여명 1",
                Author = "한국방송신문연합회",
                Publisher = "한국방송신문연합회",
                PublicationYear = 2020,
                ISBN = "9791958020979",
                Price = 99000,
                Quantity = 1,
                RegistrationDate = new DateTime(2022, 2, 18),
                CallNumber = "911.07 한16ㅇ",
                StorageLocation = "소장처",
                RegistrationNumber = "KPGG016377"
            });
            // PPT 예시 데이터 2
            books.Add(new Book
            {
                ID = 41,
                MaterialType = "단행본",
                Title = "안녕하세요",
                Author = "안녕",
                Publisher = "안녕",
                PublicationYear = 2019,
                ISBN = "12341234121",
                Price = 10000,
                Quantity = 2,
                RegistrationDate = new DateTime(2022, 2, 20),
                CallNumber = "123.45 ㄱㄴㄷ",
                StorageLocation = "중앙도서관",
                RegistrationNumber = "XYZ999999"
            });
        }

        private void LoadInitialLoanData()
        {
            loanStatuses.Clear();
            loanStatuses.Add(new LoanStatus
            {
                RecordID = 22,
                BookID = 1,
                UserIdentifier = "1",
                Quantity = 1,
                Status = "대출 중",
                LoanDate = new DateTime(2022, 2, 20, 2, 47, 0),
                IPAddress = "10.210.150.5"
            });
        }

        // =========================================================================
        // 2. CRUD 로직 및 기타 기능 메서드 (모두 포함)
        // =========================================================================

        // CREATE 로직: 도서 추가 (btnAdd_Click)
        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddEditBookForm bookForm = new AddEditBookForm();
            if (bookForm.ShowDialog() == DialogResult.OK)
            {
                Book newBook = bookForm.CurrentBook;
                newBook.ID = books.Any() ? books.Max(b => b.ID) + 1 : 1;
                books.Add(newBook);
                bookBindingSource.DataSource = null; bookBindingSource.DataSource = books;
                MessageBox.Show("새 도서가 성공적으로 등록되었습니다.", "성공");
            }
        }

        // UPDATE 로직 A: 도서 수정 (btnEdit_Click)
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count == 0) return;
            Book selectedBook = dgvBooks.SelectedRows[0].DataBoundItem as Book;
            AddEditBookForm bookForm = new AddEditBookForm(selectedBook);
            if (bookForm.ShowDialog() == DialogResult.OK)
            {
                bookBindingSource.ResetBindings(false);
                MessageBox.Show("도서 정보가 성공적으로 수정되었습니다.", "완료");
            }
        }

        // UPDATE 로직 B: 소장 정보 수정 (btnUpdateCollection_Click)
        private void btnUpdateCollection_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBookID.Text)) return;
            int idToUpdate = int.Parse(txtBookID.Text);
            Book bookToUpdate = books.FirstOrDefault(b => b.ID == idToUpdate);
            if (bookToUpdate != null)
            {
                bookToUpdate.CallNumber = txtCallNumber.Text;
                bookToUpdate.StorageLocation = txtStorageLocation.Text;
                bookToUpdate.RegistrationNumber = txtRegistrationNumber.Text;
                bookBindingSource.ResetBindings(false);
                MessageBox.Show("소장 정보가 성공적으로 수정되었습니다.", "완료");
            }
        }

        // DELETE 로직: 도서 삭제 (btnDelete_Click)
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count == 0) return;
            DialogResult result = MessageBox.Show("선택한 도서를 정말로 삭제하시겠습니까?", "삭제 확인",
                                          MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Book selectedBook = dgvBooks.SelectedRows[0].DataBoundItem as Book;
                books.Remove(selectedBook);
                bookBindingSource.DataSource = null;
                bookBindingSource.DataSource = books;
                MessageBox.Show("도서가 삭제되었습니다.", "완료");
            }
        }

        // SEARCH 로직: 도서 검색 (btnSearch_Click)
        private void btnSearch_Click(object sender, EventArgs e)
        {
            ApplySearchFilter();
        }

        private void ApplySearchFilter()
        {
            string keyword = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                bookBindingSource.Filter = null;
                return;
            }
            string filterFormat =
                "Title LIKE '%{0}%' OR Author LIKE '%{0}%' OR Publisher LIKE '%{0}%'";
            string safeKeyword = keyword.Replace("'", "''");
            string filterString = string.Format(filterFormat, safeKeyword);
            try
            {
                bookBindingSource.Filter = filterString;
            }
            catch (Exception ex)
            {
                MessageBox.Show("필터 적용 중 오류가 발생했습니다: " + ex.Message, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                bookBindingSource.Filter = null;
            }
        }

        // DISPLAY/FILTER 로직: 행 선택 시 하단 정보 및 예약 필터링 (dgvBooks_SelectionChanged)
        private void dgvBooks_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count == 0)
            {
                ClearCollectionInfoFields();
                loanBindingSource.Filter = null;
                return;
            }

            Book selectedBook = dgvBooks.SelectedRows[0].DataBoundItem as Book;
            if (selectedBook != null)
            {
                // 소장 정보 TextBox에 값 할당
                txtBookID.Text = selectedBook.ID.ToString();
                txtCallNumber.Text = selectedBook.CallNumber;
                txtStorageLocation.Text = selectedBook.StorageLocation;
                txtRegistrationNumber.Text = selectedBook.RegistrationNumber;

                // dgvLoanStatus 필터링 
                loanBindingSource.Filter = $"BookID = {selectedBook.ID}";
            }
        }

        // 소장 정보 필드를 비우는 헬퍼 함수
        private void ClearCollectionInfoFields()
        {
            txtBookID.Clear(); txtCallNumber.Clear();
            txtStorageLocation.Clear(); txtRegistrationNumber.Clear();
        }

        // LOAN/RETURN 로직: 예약, 반납, 취소 버튼 
        private void btnReserve_Click(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count == 0) return;
            string userId = txtUserIdentifier.Text.Trim();
            if (string.IsNullOrEmpty(userId)) return;
            if (!int.TryParse(txtLoanQuantity.Text, out int loanQuantity) || loanQuantity <= 0) return;

            Book selectedBook = dgvBooks.SelectedRows[0].DataBoundItem as Book;
            if (selectedBook.Quantity < loanQuantity) return;

            LoanStatus newLoan = new LoanStatus
            {
                RecordID = loanStatuses.Any() ? loanStatuses.Max(l => l.RecordID) + 1 : 1,
                BookID = selectedBook.ID,
                UserIdentifier = userId,
                Quantity = loanQuantity,
                Status = "대출 중",
                LoanDate = DateTime.Now,
                IPAddress = "127.0.0.1"
            };
            loanStatuses.Add(newLoan); selectedBook.Quantity -= loanQuantity;
            loanBindingSource.ResetBindings(false); bookBindingSource.ResetBindings(false);

            dgvBooks_SelectionChanged(null, null); // 필터 갱신
            MessageBox.Show($"'{selectedBook.Title}' {loanQuantity}권 대출이 완료되었습니다.", "완료");
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dgvLoanStatus.SelectedRows.Count == 0) return;
            LoanStatus selectedLoan = dgvLoanStatus.SelectedRows[0].DataBoundItem as LoanStatus;

            if (selectedLoan != null && selectedLoan.Status == "대출 중")
            {
                loanStatuses.Remove(selectedLoan);

                Book returnedBook = books.FirstOrDefault(b => b.ID == selectedLoan.BookID);
                if (returnedBook != null) returnedBook.Quantity += selectedLoan.Quantity;

                loanBindingSource.ResetBindings(false); bookBindingSource.ResetBindings(false);
                MessageBox.Show("도서 반납이 완료되었습니다. 재고가 갱신되었습니다.", "완료");
            }
        }

        private void btnCancelReserve_Click(object sender, EventArgs e)
        {
            if (dgvLoanStatus.SelectedRows.Count == 0) return;
            LoanStatus selectedLoan = dgvLoanStatus.SelectedRows[0].DataBoundItem as LoanStatus;

            if (loanStatuses.Remove(selectedLoan))
            {
                Book cancelledBook = books.FirstOrDefault(b => b.ID == selectedLoan.BookID);
                if (cancelledBook != null) cancelledBook.Quantity += selectedLoan.Quantity;

                loanBindingSource.ResetBindings(false); bookBindingSource.ResetBindings(false);
                MessageBox.Show("기록이 취소되었고 재고가 갱신되었습니다.", "완료");
            }
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            // 1. dgvBooks에서 선택된 행이 있는지 확인합니다.
            bool isRowSelected = dgvBooks.SelectedRows.Count > 0;

            if (isRowSelected)
            {
                // ⭐⭐ A. 수정 모드 로직 (Edit Logic) ⭐⭐

                // 선택된 Book 객체를 가져옵니다.
                Book selectedBook = dgvBooks.SelectedRows[0].DataBoundItem as Book;

                // 수정 모드 생성자 호출 (기존 데이터를 전달)
                AddEditBookForm bookForm = new AddEditBookForm(selectedBook);

                if (bookForm.ShowDialog() == DialogResult.OK)
                {
                    // 데이터가 수정되었으므로 UI만 갱신
                    bookBindingSource.ResetBindings(false);
                    MessageBox.Show("도서 정보가 성공적으로 수정되었습니다.", "완료");
                }
            }
            else
            {
                // ⭐⭐ B. 추가 모드 로직 (Add Logic) ⭐⭐

                // 매개변수 없는 생성자 호출 (새로운 Book 객체로 시작)
                AddEditBookForm bookForm = new AddEditBookForm();

                if (bookForm.ShowDialog() == DialogResult.OK)
                {
                    // 새 Book 객체 가져와 ID 부여 후 리스트에 추가
                    Book newBook = bookForm.CurrentBook;
                    newBook.ID = books.Any() ? books.Max(b => b.ID) + 1 : 1;
                    books.Add(newBook);

                    // UI 갱신
                    bookBindingSource.DataSource = null;
                    bookBindingSource.DataSource = books;

                    MessageBox.Show("새 도서가 성공적으로 등록되었습니다.", "성공");
                }
            }
        }
    }
}