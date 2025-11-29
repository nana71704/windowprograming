using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

using System;
using System.Windows.Forms;
using System.Threading; // Threading은 필요하지 않을 수 있지만, 일반적으로 포함됨

namespace 도서관리시스템 // ⭐ 프로젝트의 메인 네임스페이스와 일치해야 합니다.
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // ⭐ 시작 폼을 LoginForm으로 설정하여 로그인 화면부터 시작합니다.
            Application.Run(new LoginForm());
        }
    }
}
