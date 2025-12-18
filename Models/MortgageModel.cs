using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EprojectWebApplication.Models
{
    public class MortgageModel
    {
        public decimal LoanAmount { get; set; }
        public decimal InterestRate { get; set; }
        public int LoanTermYears { get; set; }
        public decimal MonthlyPayment { get; set; }

        // Method to calculate the mortgage payment
        public void CalculateMonthlyPayment()
        {
            decimal monthlyInterestRate = InterestRate / 100 / 12;
            int totalPayments = LoanTermYears * 12;

            if (monthlyInterestRate > 0)
            {
                MonthlyPayment = LoanAmount * monthlyInterestRate /
                                 (1 - (decimal)Math.Pow(1 + (double)monthlyInterestRate, -totalPayments));
            }
            else
            {
                MonthlyPayment = LoanAmount / totalPayments;
            }
        } 
    }
}