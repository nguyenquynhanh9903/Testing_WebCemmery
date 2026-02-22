using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace QuynhAnh_15_N2_TestWebCemmery
{
    //Phương thức dùng chung cho tất cả các unittest
    public class PTDC_15_QuynhAnh
    {
        //Khai báo thuộc tính là public để các UnitTest dùng chung
        public IWebDriver driver_15_QuynhAnh = new ChromeDriver();

        public PTDC_15_QuynhAnh() { }


        //15_QuynhAnh
        //Phương thức truy cập vào trang chủ của trang web
        public void DieuHuongVaoTrangChu_15_QuynhAnh()
        {
            driver_15_QuynhAnh.Navigate().GoToUrl("https://cemmery.com/");
        }

        //15_QuynhAnh
        //Phương thức truy cập vào trang login
        public void Login_15_QuynhAnh(string email_15_QuynhAnh, string password_15_QuynhAnh)
        {
            //bắt đầu ở giao diện trang chủ
            DieuHuongVaoTrangChu_15_QuynhAnh();

            //truy cập vào trang đăng nhập
            driver_15_QuynhAnh.FindElement(By.XPath("/html/body/div[1]/header/div/div/div/div[3]/ul/li[3]/a")).Click();

            //nghỉ 2s rồi mới tiến hành nhập email, password
            Thread.Sleep(2000);

            //nhập email người dùng
            driver_15_QuynhAnh.FindElement(By.Id("customer_email")).SendKeys(email_15_QuynhAnh);

            //nhập password
            driver_15_QuynhAnh.FindElement(By.Id("customer_password")).SendKeys(password_15_QuynhAnh);

            //nhấn nút đăng nhập
            driver_15_QuynhAnh.FindElement(By.XPath("/html/body/div[1]/main/div/div/div/div[2]/div[1]/div/div[1]/div[1]/form/div[5]/div/input")).Click();
        }

        //15_QuynhAnh
        //Phương thức trả về tên người dùng 
        public string GetName_15_QuynhAnh()
        {
            return driver_15_QuynhAnh.FindElement(By.XPath("//*[@id=\"lama-theme\"]/div[1]/main/div[1]/div/div[1]/div/div[2]/div/span")).Text;
        }

        //15_QuynhAnh
        //Phương thức thông báo trả về lỗi khi đăng nhập không thành công
        public string GetAlertMessage_15_QuynhAnh()
        {
            return driver_15_QuynhAnh.FindElement(By.XPath("/html/body/div[1]/main/div/div/div/div[2]/div[1]/div/div[1]/div[1]/form/div[1]/ul/li")).Text;
        }


        //Phương thức truy cập vào trang tìm kiếm 
        public void Search_15_QuynhAnh(string keyword)
        {
            //bắt đầu ở giao diện trang chủ
            DieuHuongVaoTrangChu_15_QuynhAnh();

            //Truy cập vào trang tìm kiếm
            driver_15_QuynhAnh.FindElement(By.XPath("/html/body/div[1]/header/div/div/div/div[3]/ul/li[1]/a")).Click();

            //Nhập từ khóa vào ô tìm kiếm
            driver_15_QuynhAnh.FindElement(By.ClassName("search_box")).SendKeys(keyword);

            //Nhấn nút tìm kiếm
            driver_15_QuynhAnh.FindElement(By.XPath("//*[@id=\"go\"]")).Click();
        }


        //Phương thức trả về từ khóa
        public string KwName_15_QuynhAnh()
        {
            return driver_15_QuynhAnh.FindElement(By.XPath("//*[@id=\"search\"]/p/strong")).Text;
        }


        //Phương thức trả về thông báo khi tìm kiếm thất bại
        public string ResultCannotFind_15_QuynhAnh()
        {
            return driver_15_QuynhAnh.FindElement(By.XPath("/html/body/div[1]/main/div/div/div/div/div[2]/div/div/h2")).Text;
        }
    }
}
