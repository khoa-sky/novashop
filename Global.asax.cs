using System;
using System.Data.Entity;
using System.Web;
using NovaShop.Models;

namespace NovaShop
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            // Tự động khởi tạo CSDL và nạp đủ 58+ sản phẩm thời trang NOVA.VN (giữ nguyên dữ liệu hiện có)
            Database.SetInitializer(new ShopDbInitializer());
            try
            {
                ShopDbInitializer.EnsureExpandedCatalog();
            }
            catch
            {
                // Bỏ qua an toàn nếu SQL LocalDB chưa sẵn sàng tại thời điểm khởi động
            }
        }
    }
}
