using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace QuynhAnh_15_N2_TestWebCemmery
{
   //Kiểm thử chức năng Đăng nhập
    [TestClass]
    public class TestLogin_15_QuynhAnh
    {
        public TestLogin_15_QuynhAnh() { }

        //Tạo đối tượng TestContext và khai báo phương thức get, set
        public TestContext TestContext { get; set; }
      

        public PTDC_15_QuynhAnh QuynhAnh_15_method = new PTDC_15_QuynhAnh();

        #region Additional test attributes
        //
        // You can use the following additional attributes as you write your tests:
        //
        // Use ClassInitialize to run code before running the first test in the class
        // [ClassInitialize()]
        // public static void MyClassInitialize(TestContext testContext) { }
        //
        // Use ClassCleanup to run code after all tests in a class have run
        // [ClassCleanup()]
        // public static void MyClassCleanup() { }
        //
        // Use TestInitialize to run code before running each test 
        // [TestInitialize()]
        // public void MyTestInitialize() { }
        //
        // Use TestCleanup to run code after each test has run
        // [TestCleanup()]
        // public void MyTestCleanup() { }
        //
        #endregion

        [TestMethod]
        public void TC1_1_LoginSuccess()//15_QuynhAnh_Đăng nhập thành công
        {
            //Truyền dữ liệu email, password
            string email_15_QuynhAnh = "nnquynhanh1308@gmail.com";
            string password_15_QuynhAnh = "nnqa3115";

            //Tự động điền email và password 
            QuynhAnh_15_method.Login_15_QuynhAnh(email_15_QuynhAnh, password_15_QuynhAnh);

            //Lấy url thực tế là url sau khi click nút Đăng nhập
            string actualurl_15_QuynhAnh = QuynhAnh_15_method.driver_15_QuynhAnh.Url;

            //Đặt url kỳ vọng là url đăng nhập thành công vào trang account
            string expectedurl_15_QuynhAnh = "https://cemmery.com/account";

            //So sánh url kỳ vọng với url thực tế
            Assert.AreEqual(expectedurl_15_QuynhAnh, actualurl_15_QuynhAnh);

            //Kiểm tra xem có tồn tại user hay chưa
            Assert.IsTrue(QuynhAnh_15_method.GetName_15_QuynhAnh().Contains("Nguyễn Ngọc Quỳnh Anh"));

            //Dừng 2s rồi đóng Chrom
            Thread.Sleep(2000);
            QuynhAnh_15_method.driver_15_QuynhAnh.Quit();
        }


        [TestMethod]
        public void TC1_2_LoginWithWrongEmail()
        {
            //Truyền dữ liệu email, password
            string email_15_QuynhAnh = "nnquynhanh@gmail.com";
            string password_15_QuynhAnh = "nnqa3115";

            //Tự động điền email và password 
            QuynhAnh_15_method.Login_15_QuynhAnh(email_15_QuynhAnh, password_15_QuynhAnh);

            //Cảnh báo sau khi nhấn nút đăng nhập
            string actalert_15_QuynhAnh = QuynhAnh_15_method.GetAlertMessage_15_QuynhAnh();
            string expectalert_15_QuynhAnh = "Thông tin đăng nhập không hợp lệ.";

            Assert.AreEqual(expectalert_15_QuynhAnh, actalert_15_QuynhAnh);

            //Dừng 2s rồi đóng Chrom
            Thread.Sleep(2000);
            QuynhAnh_15_method.driver_15_QuynhAnh.Quit();

        }


        [TestMethod]
        public void TC1_3_LoginWithWrongPassword()
        {
            //Truyền dữ liệu email, password
            string email_15_QuynhAnh = "nnquynhanh1308@gmail.com";
            string password_15_QuynhAnh = "aaaaaaaaaaaa";

            //Tự động điền email và password 
            QuynhAnh_15_method.Login_15_QuynhAnh(email_15_QuynhAnh, password_15_QuynhAnh);

            //Cảnh báo sau khi nhấn nút đăng nhập
            string actalert_15_QuynhAnh = QuynhAnh_15_method.GetAlertMessage_15_QuynhAnh();
            string expectalert_15_QuynhAnh = "Thông tin đăng nhập không hợp lệ.";

            //Kiểm tra thông tin lỗi trả về có đùng với kỳ vọng không
            Assert.AreEqual(expectalert_15_QuynhAnh, actalert_15_QuynhAnh);

            //Dừng 2s rồi đóng Chrom
            Thread.Sleep(2000);
            QuynhAnh_15_method.driver_15_QuynhAnh.Quit();

        }


        [TestMethod]
        public void TC1_4_LoginWithUnregisteredAccount()
        {
            //Truyền dữ liệu email, password
            string email_15_QuynhAnh = "quynhanh15@gmail.com";
            string password_15_QuynhAnh = "nnnnnnnnnnn";

            //Tự động điền email và password 
            QuynhAnh_15_method.Login_15_QuynhAnh(email_15_QuynhAnh, password_15_QuynhAnh);

            //Cảnh báo sau khi nhấn nút đăng nhập
            string actalert_15_QuynhAnh = QuynhAnh_15_method.GetAlertMessage_15_QuynhAnh();
            string expectalert_15_QuynhAnh = "Thông tin đăng nhập không hợp lệ.";

            //Kiểm tra xem thông tin lỗi trả về có giống với kỳ vọng không
            Assert.AreEqual(expectalert_15_QuynhAnh, actalert_15_QuynhAnh);

            //Dừng 1s rồi đóng Chrom
            Thread.Sleep(2000);
            QuynhAnh_15_method.driver_15_QuynhAnh.Quit();

        }


        [TestMethod]
        public void TC1_5_Login_DoNotEnterEmail()
        {
            //Truyền dữ liệu email, password
            string email_15_QuynhAnh = "";
            string password_15_QuynhAnh = "nnqa3115";

            //Tự động điền email và password 
            QuynhAnh_15_method.Login_15_QuynhAnh(email_15_QuynhAnh, password_15_QuynhAnh);

            //Url thực tế là url sau khi nhấn nút đăng nhập
            string actualurl_15_QuynhAnh = QuynhAnh_15_method.driver_15_QuynhAnh.Url;
            //Url kỳ vọng là url của trang login bởi vì đăng nhập không thành công
            string expectedurl_15_QuynhAnh = "https://cemmery.com/account/login";

            //So sánh url kỳ vọng với url thực tế
            Assert.AreEqual(expectedurl_15_QuynhAnh, actualurl_15_QuynhAnh);

            //Dừng 1s rồi đóng Chrom
            Thread.Sleep(2000);
            QuynhAnh_15_method.driver_15_QuynhAnh.Quit();
        }


        [TestMethod]
        public void TC1_6_Login_DoNotEnterPassword()
        {
            //Truyền dữ liệu email, password
            string email_15_QuynhAnh = "nnquynhanh1308@gmail.com";
            string password_15_QuynhAnh = "";

            //Tự động điền email và password 
            QuynhAnh_15_method.Login_15_QuynhAnh(email_15_QuynhAnh, password_15_QuynhAnh);

            //Url thực tế là url sau khi nhấn nút đăng nhập
            string actualurl_15_QuynhAnh = QuynhAnh_15_method.driver_15_QuynhAnh.Url;
            //Url kỳ vọng là url của trang login bởi vì đăng nhập không thành công
            string expectedurl_15_QuynhAnh = "https://cemmery.com/account/login";

            //So sánh url kỳ vọng với url thực tế
            Assert.AreEqual(expectedurl_15_QuynhAnh, actualurl_15_QuynhAnh);

            //Dừng 1s rồi đóng Chrom
            Thread.Sleep(2000);
            QuynhAnh_15_method.driver_15_QuynhAnh.Quit();
        }


        [TestMethod]
        public void TC1_7_Login_EmailFormatIsIncorrect()
        {
            //Truyền dữ liệu email, password
            string email_15_QuynhAnh = "nnquynhanh1308";
            string password_15_QuynhAnh = "nnqa3115";

            //Tự động điền email và password 
            QuynhAnh_15_method.Login_15_QuynhAnh(email_15_QuynhAnh, password_15_QuynhAnh);

            //Url thực tế là url sau khi nhấn nút đăng nhập
            string actualurl_15_QuynhAnh = QuynhAnh_15_method.driver_15_QuynhAnh.Url;
            //Url kỳ vọng là url của trang login bởi vì đăng nhập không thành công
            string expectedurl_15_QuynhAnh = "https://cemmery.com/account/login";

            //So sánh url kỳ vọng với url thực tế
            Assert.AreEqual(expectedurl_15_QuynhAnh, actualurl_15_QuynhAnh);

            //Dừng 1s rồi đóng Chrom
            Thread.Sleep(2000);
            QuynhAnh_15_method.driver_15_QuynhAnh.Quit();
        }
    }
}
