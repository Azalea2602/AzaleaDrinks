using System;
using System.Collections.Generic;
using System.Linq;
using AzaleaDrinks.Models;

namespace AzaleaDrinks.Models
{
    public class InvoiceRepository
    {
        public int Checkout(int userId, List<AzaleaDrinks.Models.CartItem> items)
        {
            if (items == null || items.Count == 0)
                return 0;

            using (AzaleaDrinks.Entities1 db = new AzaleaDrinks.Entities1())
            {
                decimal total = items.Sum(i => i.LineTotal);
                Invoice invoice = new Invoice
                {
                    UserId = userId,
                    CreatedAt = DateTime.Now,
                    TotalAmount = total
                };
                db.Invoices.Add(invoice);
                db.SaveChanges();
                foreach (var item in items)
                {
                    InvoiceDetail detail = new InvoiceDetail
                    {
                        InvoiceId = invoice.InvoiceId,
                        ProductId = item.ProductId,
                        ProductName = item.Name,
                        UnitPrice = item.Price,
                        Quantity = item.Quantity
                    };
                    db.InvoiceDetails.Add(detail);
                }
                db.SaveChanges();
                return invoice.InvoiceId;
            }
        }
        public List<AzaleaDrinks.Models.CartItem> Details(int invoiceId, int userId)
        {
            using (AzaleaDrinks.Entities1 db = new AzaleaDrinks.Entities1())
            {
                var details = (from d in db.InvoiceDetails
                               join i in db.Invoices
                               on d.InvoiceId equals i.InvoiceId
                               where d.InvoiceId == invoiceId && i.UserId == userId
                               select new AzaleaDrinks.Models.CartItem
                               {
                                   ProductId = d.ProductId ?? 0,
                                   Name = d.ProductName,
                                   Price = d.UnitPrice,
                                   Quantity = d.Quantity
                               }).ToList();
                return details;
            }
        }
        public decimal Total(int invoiceId, int userId)
        {
            using (AzaleaDrinks.Entities1 db = new AzaleaDrinks.Entities1())
            {
                var invoice = db.Invoices.FirstOrDefault(i =>
                    i.InvoiceId == invoiceId && i.UserId == userId);
                if (invoice == null)
                    return 0;
                return invoice.TotalAmount;
            }
        }
    }

}