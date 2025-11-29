using System;

namespace 도서관리시스템
{
    public class LoanStatus
    {
        public int RecordID { get; set; }        // 기록 번호
        public int BookID { get; set; }          // 도서 번호
        public string UserIdentifier { get; set; } // 식별 번호 (대출자)
        public int Quantity { get; set; }        // 수량
        public string Status { get; set; }       // 상태 ("대출 중", "예약 중")
        public DateTime LoanDate { get; set; }   // 대여 시작일
        public DateTime DueDate { get; set; }    // 반납 예정일
        public string IPAddress { get; set; }    // 대여 IP
    }
}
