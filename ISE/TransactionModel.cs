using System;
using System.Collections.Generic;
using System.Text;

namespace ISE
{
    public enum Category
    {
        Food,
        Subscriptions,
        Entertainment,
        Purchases,
        Health,
        Job,
        SavedMoney
    }
    public enum EntryType
    { 
        Expense,
        Income,
        Saving
    }

    public class TransactionModel
    {
        public int Id {  get; set; }
        public string? Date { get; set; }
        public decimal Amount { get; set; }
        public Category Category { get; set; }
        public EntryType EntryType { get; set; }

        public TransactionModel() { }
        public TransactionModel(string date, decimal amount, Category category, EntryType entryType)
        {
            this.Date = date;
            this.Amount = amount;
            this.Category = category;
            this.EntryType = entryType;
        }
    }
}
