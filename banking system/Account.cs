using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Xml.Linq;

namespace banking_system
{
    public class Account
    {
        public int AccountNumber { get; set; }
        public string AccountHolder { get; set; }
        public double Balance { get; set; }
        public double LoanAmount { get; set; }
        public double InterestRate { get; set; }

        public void Deposite(double amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                Console.WriteLine("Successfully deposited " + amount + " New Balance " + Balance);
            }
            else
            {

                Console.WriteLine("Invalid deposite amoount.");
            }

        }
        public void Withdraw(double amount)
        {
            if (amount > 0 && amount <= Balance)
            {
                Balance -= amount;
                Console.WriteLine("Successfully withdrew " + amount + "New Balance: " + Balance);
            }
            else
            {
                Console.WriteLine("Invalid amount or insufficient funds.");
            }
        }
        public void SendMoney(Account sender,Account receiver, double amount)
        {
           
                if (amount <= 0)
                {
                    Console.WriteLine("Invalid transfer amount.");
                    return;
                }
            if (sender.Balance < amount)
            {
                Console.WriteLine("Transfer Failed: Insufficient balance.");
                Console.WriteLine($"Your current balance is: {sender.Balance}");
                return;
            }
            sender.Balance -= amount;
            receiver.Balance += amount;

            Console.WriteLine($"\nSuccessfully transferred {amount} to {receiver.AccountHolder}");
            Console.WriteLine($"Transfer Complete. {receiver.AccountHolder} now has {receiver.Balance}");
            Console.WriteLine($"Your new balance is: {sender.Balance}");
        }
       public void TakeLoan(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Invalid loan amount.");
                return;
            }

            double interestOnLoan = amount * (InterestRate / 100);
            double totalLoan = amount + interestOnLoan;

            LoanAmount += totalLoan;
            Balance += amount;

            Console.WriteLine(" Loan Approve");
            Console.WriteLine($"Loan Amount: {amount}");
            Console.WriteLine($"Interest Rate: {InterestRate}%");
            Console.WriteLine($"Interest on Loan: {interestOnLoan}");
            Console.WriteLine($"Total Loan to Repay: {totalLoan}");
        }
        
        public void ApplyInterest()
        {
            double interestAmount = Balance * (InterestRate / 100);
            Balance = Balance + interestAmount;

            Console.WriteLine($" Interest Processed ");
            Console.WriteLine($"Account Type Rate: {InterestRate}%");
            Console.WriteLine($"Amount Added: ${interestAmount}");
            Console.WriteLine($"New Balance: ${Balance}");
        }
        public void DisplayInfo()
        {
            Console.WriteLine($"\n--- Account Details ---");
            Console.WriteLine($"Holder: {AccountHolder}");
            Console.WriteLine($"Account Number: {AccountNumber}");
            Console.WriteLine($"Balance: ${Balance}");
            Console.WriteLine($"Loan Owed: ${LoanAmount}");
            Console.WriteLine($"Interest Rate: {InterestRate}%");
        }
    }
}

