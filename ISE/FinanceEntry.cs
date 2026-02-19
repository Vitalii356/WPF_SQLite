using System;
using System.Collections.Generic;
using System.Text;

namespace ISE
{
    public enum Category
    {
        Food,
        Subscriptions,
        Entertaimnet,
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

    public class FinanceEntry
    {
        public int Id {  get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public Category Category { get; set; }
        public EntryType EntryType { get; set; }



    }
}
