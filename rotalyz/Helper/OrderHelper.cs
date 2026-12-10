using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using rotalyz.Model.Enum;
using Rotalyz.Data;
using Rotalyz.Entities;

namespace rotalyz.Helpers
{
    public static class OrderHelper
    {
        public static bool TryGetOrderIdFromGrid(DataGridView grid, int rowIndex, out long orderId)
        {
            orderId = 0;

            if (rowIndex < 0 || rowIndex >= grid.Rows.Count)
                return false;

            object? cellValue = grid.Rows[rowIndex].Cells["Id"].Value;
            if (cellValue == null)
                return false;

            orderId = Convert.ToInt64(cellValue);
            return true;
        }

        public static async Task<bool> TryCancelOrderAsync(
            AppDbContext context,
            long? selectedOrderId,
            Expression<Func<Order, bool>> ownershipFilter,
            bool restoreStock,
            bool clearCourier = false)
        {
            if (selectedOrderId == null)
            {
                MessageBox.Show("Lütfen bir sipariş seçin.");
                return false;
            }

            var order = await context.Orders
                .Where(o => o.Id == selectedOrderId.Value)
                .FirstOrDefaultAsync(ownershipFilter);

            if (order == null)
            {
                MessageBox.Show("Sipariş bulunamadı veya size ait değil.");
                return false;
            }

            if (order.Status == OrderStatus.Delivered)
            {
                MessageBox.Show("Teslim edilmiş sipariş iptal edilemez.");
                return false;
            }

            if (order.Status == OrderStatus.Cancelled)
            {
                MessageBox.Show("Bu sipariş zaten iptal edilmiş.");
                return false;
            }

            DialogResult result = MessageBox.Show(
                "Bu siparişi iptal etmek istediğinize emin misiniz?",
                "Sipariş İptali",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return false;

            if (restoreStock)
            {
                await RestoreOrderStockAsync(context, order.Id);
            }

            if (clearCourier)
            {
                order.CourierId = null;
            }

            order.Status = OrderStatus.Cancelled;

            await context.SaveChangesAsync();

            MessageBox.Show("Sipariş başarıyla iptal edildi.");
            return true;
        }

        private static async Task RestoreOrderStockAsync(AppDbContext context, long orderId)
        {
            var orderItems = await context.OrderItems
                .Include(oi => oi.Product)
                .Where(oi => oi.OrderId == orderId)
                .ToListAsync();

            foreach (var item in orderItems)
            {
                if (item.Product != null)
                {
                    item.Product.Stock += item.Quantity;
                }
            }
        }
    }
}
