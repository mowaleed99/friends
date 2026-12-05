using System;

namespace Friends.Models
{
    public class InvoiceRecord
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public decimal Total { get; set; }
        public decimal Profit { get; set; }
        public string Type { get; set; } = string.Empty;
    }

    public class InventoryItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Barcode { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Specs { get; set; } = string.Empty;
        public decimal BuyPrice { get; set; }
        public decimal Price { get; set; }
        public decimal WholesalePrice { get; set; }
        public decimal Qty { get; set; }
    }

    public class CapitalEntry
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public string EntryType { get; set; } = string.Empty;
    }

    public class FixedAsset
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime PurchaseDate { get; set; }
        public decimal Cost { get; set; }
        public decimal AnnualRate { get; set; }

        public decimal MonthlyDepreciation => Math.Round(Cost * (AnnualRate / 100m) / 12m, 2);

        public decimal AccumulatedDepreciation
        {
            get
            {
                var months = ((DateTime.Today.Year - PurchaseDate.Year) * 12) + DateTime.Today.Month - PurchaseDate.Month;
                if (months < 0) months = 0;
                var acc = MonthlyDepreciation * months;
                return acc > Cost ? Cost : acc;
            }
        }

        public decimal BookValue => Math.Max(0, Cost - AccumulatedDepreciation);
    }

    public class ExpenseEntry
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Category { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }

    public class Supplier
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public decimal Balance { get; set; }
    }

    public class InvoiceLine
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public decimal Qty { get; set; }
        public decimal BuyPrice { get; set; }
        public decimal SellPrice { get; set; }
        public decimal LineTotal => Qty * SellPrice;
        public decimal LineProfit => Qty * (SellPrice - BuyPrice);
    }

    public class RepairTicket
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Device { get; set; } = string.Empty;
        public string Issue { get; set; } = string.Empty;
        public string Status { get; set; } = "قيد الصيانة";
        public decimal Cost { get; set; }
        public DateTime Date { get; set; }
    }

    public class Partner
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal SharePercent { get; set; }
        public decimal CapitalPaid { get; set; }
    }

    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public decimal Balance { get; set; }
    }

    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public decimal BaseSalary { get; set; }
        public decimal Bonus { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetSalary => BaseSalary + Bonus - Deductions;
    }

    public class ContractRecord
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal Remaining => TotalAmount - PaidAmount;
        public DateTime NextDueDate { get; set; }
    }

    public class StockBatch
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public int BatchNumber { get; set; }
        public decimal QtyRemaining { get; set; }
        public decimal BuyPrice { get; set; }
        public DateTime Date { get; set; }
    }

    public class QuotationRecord
    {
        public int Id { get; set; }
        public string QuoteNo { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public decimal Total { get; set; }
        public string ItemsSummary { get; set; } = string.Empty;
    }
}
