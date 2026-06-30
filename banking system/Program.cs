using banking_system;
class program
{

    static void Main(string[] args)
    {

        Console.WriteLine("Welcome to the Bank Application!");
        string registeredName = "";
        int registeredAccNum = 0;
        string registeredPassword = "";
        string registeredTypeChoice = "";
        double registeredStartingBalance = 0;
        string registeredaddress = "";
        int registeredcontact = 0;

        Account userAccount = null;
        Account TransferAccount = null;

        bool isAuthenticated = false;

        while (!isAuthenticated)
        {
            Console.WriteLine("1. Register / Sign Up");
            Console.WriteLine("2. Login");
            Console.WriteLine("3. Exit ");
            Console.Write("Enter your choice (1-3): ");
            string gatewayChoice = Console.ReadLine();

            if (gatewayChoice == "1")
            {
                Console.Write("Enter Account Holder Name: ");
                registeredName = Console.ReadLine();

                Console.Write("Enter Account Number: ");
                registeredAccNum = int.Parse(Console.ReadLine());

                Console.Write("Enter Your Address: ");
                registeredaddress = Console.ReadLine();

                Console.Write("Enter Your Contact Number: ");
                registeredcontact = int.Parse(Console.ReadLine());

                Console.Write("Set a  Password: ");
                registeredPassword = Console.ReadLine();


                Console.WriteLine("\nChoose Account Type:");
                Console.WriteLine("1. Savings Account");
                Console.WriteLine("2. Current Account");
                Console.WriteLine("3. Fixed Deposit Account");
                Console.Write("Enter your choice (1-3): ");
                registeredTypeChoice = Console.ReadLine();
                Console.Write("Enter Starting Balance: ");
                registeredStartingBalance = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Account Registered Successfully! Please login now.");
            }


            else if (gatewayChoice == "2")
            {
                if (string.IsNullOrEmpty(registeredName))
                {
                    Console.WriteLine(" You must register first!");
                    continue;
                }

                Console.Write("Enter Account Number: ");
                int loginAcc = int.Parse(Console.ReadLine());

                Console.Write("Enter Password: ");
                string loginPass = Console.ReadLine();

                if (loginAcc == registeredAccNum && loginPass == registeredPassword)
                {
                    Console.WriteLine("Login Successful!");
                    isAuthenticated = true;
                    if (registeredTypeChoice == "1")
                    {
                        userAccount = new Saving_Account();
                    }
                    else if (registeredTypeChoice == "2")
                    {
                        userAccount = new CurrentAccount();
                    }
                    else
                    {
                        userAccount = new FixedDepositAccount();
                    }

                    userAccount.AccountHolder = registeredName;
                    userAccount.AccountNumber = registeredAccNum;
                    userAccount.Balance = registeredStartingBalance;


                }
                else
                {
                    Console.WriteLine("Invalid Account Number or Password. Access Denied.");
                }
            }
            else if (gatewayChoice == "3")
            {
                Console.WriteLine("Exiting.");
                return;
            }
        }

            bool running = true;
            while (running)
            {
                Console.WriteLine("\n Main Menu");
                Console.WriteLine("1. Deposit Money");
                Console.WriteLine("2. Withdraw Money");
                Console.WriteLine("3. Take a Loan");
                Console.WriteLine("4. Send Money");
                Console.WriteLine("5. Add Interest (Based on Acc Type)");
                Console.WriteLine("6. View All Account Details");
                Console.WriteLine("7. Exit");
                Console.Write("Enter choice (1-7): ");
            int menuChoice;

            try
            {
                menuChoice = Convert.ToInt32(Console.ReadLine());
            }
            catch
            {
                Console.WriteLine("Invalid input! Please enter a number between 1 and 7.");
                continue;
            }


            switch (menuChoice)
                {
                case 1:
                    Console.Write("Enter deposit amount: ");

                    double depositAmount;
                    while (!double.TryParse(Console.ReadLine(), out depositAmount))
                    {
                        Console.Write("Invalid amount! Enter again: ");
                    }

                    userAccount.Deposite(depositAmount);
                    break;

                case 2:
                    Console.Write("Enter withdrawal amount: ");

                    double withdrawAmount;
                    while (!double.TryParse(Console.ReadLine(), out withdrawAmount))
                    {
                        Console.Write("Invalid amount! Enter again: ");
                    }

                    userAccount.Withdraw(withdrawAmount);
                    break;

                case 3:
                    Console.Write("Enter loan amount: ");

                    double loanAmount;
                    while (!double.TryParse(Console.ReadLine(), out loanAmount))
                    {
                        Console.Write("Invalid amount! Enter again: ");
                    }

                    userAccount.TakeLoan(loanAmount);
                    break;

                case 4:
                    Console.WriteLine("\n Enter Receiver's Details");
                    Console.Write("Receiver Name: ");
                    string rName = Console.ReadLine();
                    Console.Write("Receiver Account Number: ");
                    int rNum = int.Parse(Console.ReadLine());

         
                    if (TransferAccount == null || TransferAccount.AccountNumber != rNum)
                    {
    
                        TransferAccount = new CurrentAccount();
                        TransferAccount.AccountHolder = rName;
                        TransferAccount.AccountNumber = rNum;
                        TransferAccount.Balance = 0; 
                    }

                    Console.Write($"Enter amount to send to {TransferAccount.AccountHolder}: ");
                    double amountToSend;
                    while (!double.TryParse(Console.ReadLine(), out amountToSend))
                    {
                        Console.Write("Invalid amount! Enter again: ");
                    }


                    if (userAccount.Balance >= amountToSend)
                    {
                      
                        userAccount.Balance -= amountToSend;
                        TransferAccount.Balance += amountToSend;

                        Console.WriteLine($"Successfully transferred {amountToSend} to {TransferAccount.AccountHolder}");
                        Console.WriteLine($"Transfer Complete. {TransferAccount.AccountHolder} now has {TransferAccount.Balance}");
                        Console.WriteLine($"Your new balance is: {userAccount.Balance}");
                    }
                    else
                    {
                        Console.WriteLine("Transfer Failed: Insufficient balance.");
                    }
                    break;



                case 5:
                        userAccount.ApplyInterest();
                        break;

                    case 6:
                        userAccount.DisplayInfo();
                        if (TransferAccount != null)
                        {
                            Console.WriteLine("\n(Last Transfer Receiver Info)");
                            TransferAccount.DisplayInfo();
                        }
                        break;

                    case 7:
                        running = false;
                        Console.WriteLine("Thank you for using the bank application!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please choose between 1 and 7.");
                        break;
                }
            }
        }
    }
