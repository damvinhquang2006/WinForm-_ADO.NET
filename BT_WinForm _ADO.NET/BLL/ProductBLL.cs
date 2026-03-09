using System;
using System.Collections.Generic;
using System.Data;

namespace BT_WinForm__ADO.NET
{
    public class ProductBLL
    {
        // Khởi tạo đối tượng DAL để dùng lại các hàm truy vấn
        ProductDAL dal = new ProductDAL();

        public DataTable GetProductsForSearch(string name, int pageNumber, int pageSize)
        {
            return dal.SearchByPage(name, pageNumber, pageSize);
        }
    }
}