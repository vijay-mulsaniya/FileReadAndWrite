using System;
using System.Collections.Generic;
using System.Text;

namespace FileReadAndWrite.QuestPdfExamples
{
    public class InvoiceModel
    {
        public required string InvoiceNo { get; set; }
        public required string CustomerName { get; set; }
        public DateTime InvoiceDate { get; set; }
        public required List<InvoiceItem> Items { get; set; }
        public decimal GrandTotal => Items.Sum(x => x.Total);
    }

    public class InvoiceItem
    {
        public required string ItemName { get; set; }
        public int Qty { get; set; }
        public decimal Rate { get; set; }
        public decimal Total => Qty * Rate;
    }
}
