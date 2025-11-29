using System;

namespace 도서관리시스템
{
    // Book 클래스는 도서 한 권의 정보를 담는 데이터 모델입니다.
    public class Book
    {
        // 도서 목록(DataGridView)에 표시되는 주요 속성(Property) 정의

        public int ID { get; set; }          // 번호 [cite: 27]
        public string MaterialType { get; set; } // 자료유형 [cite: 27]
        public string Title { get; set; }      // 도서명 [cite: 27]
        public string SummaryTitle { get; set; } // 총서명 [cite: 27]
        public string Author { get; set; }     // 저자 [cite: 27]
        public string Publisher { get; set; }  // 출판사 [cite: 27]
        public int PublicationYear { get; set; } // 출판년도 [cite: 27]
        public string PageInfo { get; set; }   // 판차/페이지 [cite: 27]
        public string ISBN { get; set; }       // ISBN [cite: 27]
        public int Price { get; set; }       // 가격 [cite: 27]
        public int Quantity { get; set; }    // 수량 [cite: 27]
        public DateTime RegistrationDate { get; set; } // 등록일자 [cite: 27]

        // 소장 정보는 별도로 관리할 수 있지만, 여기서는 간단하게 포함했습니다.
        public string CallNumber { get; set; } // 청구기호 [cite: 27]
        public string StorageLocation { get; set; } // 소장처 [cite: 27]
        public string RegistrationNumber { get; set; } // 등록번호 [cite: 27]
    }
}
