using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace QuynhAnh_15_N2_TestWebCemmery
{
    //Kiểm thử chức năng Tìm kiếm
    [TestClass]
    public class TestSearch_15_QuynhAnh
    {
        public TestSearch_15_QuynhAnh() { }

        //Tạo đối tượng TestContext và khai báo phương thức get, set
        public TestContext TestContext { get; set; }
       

        public PTDC_15_QuynhAnh QuynhAnh_15_timKiem = new PTDC_15_QuynhAnh();


        [TestMethod]
        public void TC2_1_SearchSuccess()
        {
            //truyền dữ liệu từ khóa
            string keyword = "tee";

            //tự động nhập từ khóa và tiến hành tìm kiếm sau đó xuất kết quả ra màn hình
            QuynhAnh_15_timKiem.Search_15_QuynhAnh(keyword);

            //Kiểm tra xem keyword trả về có giống với keyword đã nhập hay không
            Assert.IsNotNull(QuynhAnh_15_timKiem.KwName_15_QuynhAnh());

            //Dừng 2s rồi đóng chrome
            Thread.Sleep(2000);
            QuynhAnh_15_timKiem.driver_15_QuynhAnh.Quit();
        }


        [TestMethod]
        public void TC2_2_SearchFail()
        {
            //Truyền dữ kiệu cho keyword
            string keyword = "áo khoác jean";

            //Tự động nhập từ khóa và tiến hành tìm kiếm
            QuynhAnh_15_timKiem.Search_15_QuynhAnh(keyword);

            //Cảnh báo sau khi nhấn nút tìm kiếm
            string resultactual = QuynhAnh_15_timKiem.ResultCannotFind_15_QuynhAnh();
            string resultexpected = "Không tìm thấy nội dung bạn yêu cầu";

            //Kiểm tra thông tin lỗi trả về có đùng với kỳ vọng không
            Assert.AreEqual(resultactual, resultexpected);

            //Dừng 2s rồi đóng chrome
            //Thread.Sleep(1000);
            //QuynhAnh_15_timKiem.driver_15_QuynhAnh.Quit();
        }
    }
}

