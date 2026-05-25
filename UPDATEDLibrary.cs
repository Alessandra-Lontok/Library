using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] Source_Info = File.ReadAllLines(@"Library Login Info.txt");
            List<string> User = new List<string>();
            List<string> Role = new List<string>();
            List<string> Password = new List<string>();

            List<string> Current_Login = new List<string> { "Guest", "", "" };

            string[] Source_Book = File.ReadAllLines(@"Books.txt");
            List<string> Title = new List<string>();
            List<string> Author = new List<string>();
            List<string> Availability = new List<string>();
            List<string> BookNum = new List<string>();

            List<string> Status = new List<string>();   

            Queue<string> BorrowQueue = new Queue<string>();
            List<string> BookRequests = new List<string>();

            Library_Info(Source_Info, User, Password, Role);
            Book_Info(Source_Book, Title, Author, Availability, Status, BookNum);

           //Printing(Status);

            bool exit = false;

            while (exit == false)
            {
                string input = "";

                Console.Clear();
                Console.WriteLine("==========================================");
                Console.WriteLine("Welcome to the Library [" + Current_Login[0] + "]");
                Console.WriteLine("------------------------------------------");
                Console.WriteLine("[1] Login");
                Console.WriteLine("[2] Logout");
                Console.WriteLine("[3] Register");
                if (Current_Login[2] == "Student")
                {
                    Console.WriteLine("[4] Enter Student Menu");
                }
                else if (Current_Login[2] == "Librarian")
                {

                }
                Console.WriteLine("[X] Exit");
                Console.WriteLine("==========================================");
                input = Console.ReadLine();

                if (input.ToUpper() == "X")
                {
                    Console.Clear();
                    Console.WriteLine("==========================================");
                    Console.WriteLine("Exiting the Program...");
                    Console.WriteLine("Press enter to continue...");
                    Console.WriteLine("==========================================");
                    Console.ReadKey();
                    exit = true;
                }
                else if (input == "1")
                {
                    Console.Clear();
                    Console.WriteLine("==========================================");
                    Console.WriteLine("Entering Login Menu...");
                    Console.WriteLine("Press enter to continue...");
                    Console.WriteLine("==========================================");
                    Console.ReadKey();

                    Login(Current_Login, Source_Info, User, Password, Role);

                    if (Current_Login[2] == "Student")
                    {
                        Console.Clear();
                        Console.WriteLine("==========================================");
                        Console.WriteLine("Entering Student Menu...");
                        Console.WriteLine("Press enter to continue...");
                        Console.WriteLine("==========================================");
                        Console.ReadKey();

                        Student_Menu(Current_Login, Title, Author, Availability, BorrowQueue, BookRequests, BookNum, Status);
                    }
                    else if (Current_Login[2] == "Librarian")
                    {
                        Console.Clear();
                        Console.WriteLine("==========================================");
                        Console.WriteLine("Entering Librarian Menu...");
                        Console.WriteLine("Press enter to continue...");
                        Console.WriteLine("==========================================");
                        Console.ReadKey();

                        Librarian_Menu(Current_Login, Title, Author, Availability, BorrowQueue, BookRequests, BookNum, Status);
                    }
                }
                else if (input == "2")
                {
                    Console.Clear();
                    Console.WriteLine("==========================================");
                    Console.WriteLine("Logging off...");
                    Console.WriteLine("Press enter to continue...");
                    Console.WriteLine("==========================================");
                    Console.ReadKey();

                    Logoff(Current_Login);
                }
                else if (input == "3")
                {
                    Console.Clear();
                    Console.WriteLine("==========================================");
                    Console.WriteLine("Entering Register menu...");
                    Console.WriteLine("Press enter to continue...");
                    Console.WriteLine("==========================================");
                    Console.ReadKey();

                    Register(User, Password, Role);
                }
                else if (input == "4")
                {
                    Console.Clear();
                    Console.WriteLine("==========================================");
                    Console.WriteLine("Entering Student menu...");
                    Console.WriteLine("Press enter to continue...");
                    Console.WriteLine("==========================================");
                    Console.ReadKey();

                    Student_Menu(Current_Login, Title, Author, Availability, BorrowQueue, BookRequests, BookNum, Status);
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("==========================================");
                    Console.WriteLine("Invalid input...");
                    Console.WriteLine("Press enter to continue...");
                    Console.WriteLine("==========================================");
                    Console.ReadKey();
                }
            }

            Console.ReadKey();
        }

        //====================[Info Splitting Page]=====================
        static void Library_Info(string[] Source_File, List<string> User, List<string> Password, List<string> Role)
        {
            for (int i = 0; i < Source_File.Length; i++)
            {
                string[] temp = Source_File[i].Split(',');

                User.Add(temp[0]);
                Password.Add(temp[1]);
                Role.Add(temp[2]);
            }
        }
        static void Book_Info(string[] Source_Book, List<string> Title, List<string> Author, List<string> Availability, List<string> Status,List<string> BookNum)
        {
            for (int i = 0; i < Source_Book.Length; i++)
            {
                string[] temp = Source_Book[i].Split(',');

                Title.Add(temp[0]);
                Author.Add(temp[1]);
                Availability.Add(temp[2]);
                Status.Add(temp[3]);
                BookNum.Add(temp[4]);

            }
        }
        static void Printing(List<string> Password)
        {
            foreach (string var in Password)
            {
                Console.WriteLine(var);
            }
        }

        //=================[Account Verification Menu]==================
        static void Login(List<string> Current_Login, string[] Source_Info, List<string> User, List<string> Password, List<string> Role)
        {
            bool exit = false;

            while (exit == false)
            {
                string user_name = "";
                string user_password = "";
                string user_role = "";

                bool verify = false;

                Console.Clear();
                Console.WriteLine("==========================================");
                Console.WriteLine("Login Menu");
                Console.WriteLine("------------------------------------------");
                Console.WriteLine("[X] Exit");
                Console.Write("Username: ");
                user_name = Console.ReadLine();
                if (user_name.ToUpper() == "X")
                {
                    exit = true;
                    break;
                }
                Console.Write("Password: ");
                user_password = Console.ReadLine();
                if (user_password.ToUpper() == "X")
                {
                    exit = true;
                    break;
                }
                Console.Write("Role: ");
                user_role = Console.ReadLine();
                if (user_role.ToUpper() == "X")
                {
                    exit = true;
                    break;
                }
                Console.WriteLine("==========================================");

                for (int i = 0; i < User.Count; i++)
                {
                    if (user_name == User[i] && user_role == Role[i] && user_password == Password[i])
                    {
                        Current_Login[0] = user_name;
                        Current_Login[1] = user_password;
                        Current_Login[2] = user_role;

                        verify = true;
                        break;
                    }
                }

                if (verify == false)
                {
                    Console.WriteLine("Please check if username or role entered is correct");
                    Console.WriteLine("Press enter to continue...");
                    Console.ReadKey();
                }
                else
                {
                    Console.WriteLine("Login Successful!");
                    Console.WriteLine("Press enter to continue...");
                    Console.ReadKey();
                    exit = true;
                }
            }
        }
        static void Logoff(List<string> Current_Login)
        {
            Current_Login[0] = "Guest";
            Current_Login[1] = "";
            Current_Login[2] = "";
        }
        static void Register(List<string> User, List<string> Password, List<string> Role)
        {
            bool exit = false;

            while (exit == false)
            {
                bool UserName_exit = false;
                bool UserPassword_exit = false;
                bool UserRole_exit = false;

                string new_name = "";
                string new_password = "";
                string new_role = "";

                Console.Clear();
                Console.WriteLine("==========================================");
                Console.WriteLine("Register Menu");
                Console.WriteLine("------------------------------------------");

                while (UserName_exit == false)
                {
                    bool exists = false;

                    Console.WriteLine("Username:");
                    new_name = Console.ReadLine();

                    if (new_name.ToUpper() == "X")
                    {
                        exit = true;
                        break;
                    }

                    for (int i = 0; i < Password.Count; i++)
                    {
                        if (new_name == User[i])
                        {
                            exists = true;
                            break;
                        }
                    }

                    if (exists == true)
                    {
                        Console.WriteLine("Invalid input. User already exists. Please try again...");
                    }
                    else
                    {
                        UserName_exit = true;
                        break;
                    }
                }


                while (UserPassword_exit == false)
                {
                    Console.WriteLine("Password:");
                    new_password = Console.ReadLine();

                    if (new_password.ToUpper() == "X")
                    {
                        exit = true;
                        break;
                    }
                }

                while (UserRole_exit == false)
                {
                    Console.WriteLine("Role:");
                    new_role = Console.ReadLine();

                    if (new_role.ToUpper() == "X")
                    {
                        exit = true;
                        break;
                    }

                    if (new_role.ToUpper() == "LIBRARIAN")
                    {
                        Console.WriteLine("You cannot register as a Librarian");
                    }
                    else if (new_role.ToUpper() == "STUDENT")
                    {
                        UserRole_exit = true;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please try again...");
                    }
                }

                File.AppendAllText("New Library Info.txt", "" + new_name + "," + new_password + "," + new_role);
            }

        }

        //===================[Student Menu Section]======================
        static void Student_Menu(List<string> Current_Login, List<string> Title, List<string> Author, List<string> Availability, Queue<string> BorrowQueue, List<string> BookRequests, List<string> BookNum, List<string> Status)
        {
            string input = "";
            bool exit = false;

            while (exit == false)
            {
                Console.Clear();
                Console.WriteLine("==========================================");
                Console.WriteLine("Welcome to the Student Menu [" + Current_Login[0] + "]");
                Console.WriteLine("------------------------------------------");
                Console.WriteLine("[1] View Available Books");
                Console.WriteLine("[2] Borrow Books");
                Console.WriteLine("[3] View Pending Books");
                Console.WriteLine("[4] Return Borrowed Books");
                Console.WriteLine("[5] Logout");
                Console.WriteLine("[X] Exit");
                input = Console.ReadLine();

                if (input.ToUpper() == "X")
                {
                    Console.Clear();
                    Console.WriteLine("==========================================");
                    Console.WriteLine("Exiting Student Menu...");
                    Console.WriteLine("Press enter to continue...");
                    Console.WriteLine("==========================================");
                    Console.ReadKey();

                    exit = true;
                }
                else if (input == "1")
                {
                    Console.Clear();
                    Console.WriteLine("==========================================");
                    Console.WriteLine("Entering Book Viewing Menu...");
                    Console.WriteLine("Press enter to continue...");
                    Console.WriteLine("==========================================");
                    Console.ReadKey();

                    Book_Viewing(Current_Login, Title, Author, Availability, BookNum);
                    Console.WriteLine("==========================================");
                    Console.WriteLine("Press enter to continue...");
                    Console.ReadKey();

                }
                else if (input == "2")
                {
                    Console.Clear();
                    Console.WriteLine("==========================================");
                    Console.WriteLine("Entering Book Viewing Menu...");
                    Console.WriteLine("Press enter to continue...");
                    Console.WriteLine("==========================================");
                    Console.ReadKey();

                    Book_Borrowing(Current_Login, Title, Author, Availability, BorrowQueue, BookRequests, BookNum, Status);
                }
                else if (input == "3")
                {
                    Console.Clear();
                    Console.WriteLine("==========================================");
                    Console.WriteLine("Entering Queue Viewing Menu...");
                    Console.WriteLine("Press enter to continue...");
                    Console.WriteLine("==========================================");
                    Console.ReadKey();

                    View_Borrow(BookRequests, Current_Login, Availability, Status);
                }
                else if (input == "4")
                {
                    Console.Clear();
                    Console.WriteLine("==========================================");
                    Console.WriteLine("Entering Book Return Menu...");
                    Console.WriteLine("Press enter to continue...");
                    Console.WriteLine("==========================================");
                    Console.ReadKey();

                    Return_Books(BookRequests, Current_Login, Title, Availability);

                }
                else if (input == "5")
                {
                    Console.Clear();
                    Console.WriteLine("==========================================");
                    Console.WriteLine("Logging off...");
                    Console.WriteLine("Press enter to continue...");
                    Console.WriteLine("==========================================");
                    Console.ReadKey();

                    Logoff(Current_Login);
                    break;
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("==========================================");
                    Console.WriteLine("Invalid input...");
                    Console.WriteLine("Press enter to continue...");
                    Console.WriteLine("==========================================");
                    Console.ReadKey();
                }
            }
        }
        static void Book_Viewing(List<string> Current_Login, List<string> Title, List<string> Author, List<string> Availability, List<string> BookNum)
        {
            bool allunavailable = false;

            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("Available Books");
            Console.WriteLine("------------------------------------------");
            for (int i = 0; i < Title.Count; i++)
            {
                if (Current_Login[2].Contains("Student"))
                {
                    if (Availability[i] == "Available")
                    {
                        Console.WriteLine(BookNum[i] + "| [" + Title[i] + "] " + Author[i]);
                    }
                }
                else if (Current_Login[2] == "Librarian")
                {
                    Console.WriteLine(BookNum[i] +  "[" + Title[i] + "] " + Author[i]);
                }
            }

            for (int i = 0; i < Availability.Count; i++)
            {
                if (Availability[i] == "Available")
                {
                    allunavailable = false;
                    break;
                }
                else
                {
                    allunavailable = true;
                }
            }
            if (Current_Login[2] == "Student" && allunavailable == true)
            {
                Console.WriteLine("No more books are available");
            }
        }
        static void Book_Borrowing(List<string> Current_Login, List<string> Title, List<string> Author, List<string> Availability, Queue<string> BorrowQueue, List<string> BookRequests, List<string> BookNum, List<string> Status)
        {
            bool exit = false;
            string input = "";
            string history = "";

            while (exit == false)
            {
                int i = 0;
                bool exists = false;

                Console.Clear();
                Console.WriteLine("==========================================");
                Console.WriteLine("Book Borrowing Menu");
                Console.WriteLine("------------------------------------------");
                Console.WriteLine("[X] Exit");
                Console.WriteLine("------------------------------------------");

                Book_Viewing(Current_Login, Title, Author, Availability, BookNum);

                Console.WriteLine("------------------------------------------");
                Console.WriteLine("Please enter the BOOK ID [ex. 01]:");
                input = Console.ReadLine();

                if (input.ToUpper() == "X")
                {
                    exit = true;
                    break;
                }

                for (i = 0; i < Title.Count; i++)
                {
                    if (input == BookNum[i] && Availability[i] == "Available")
                    {
                        exists = true;
                        break;
                    }
                }

                


                if (exists == true)
                {
                    bool alreadyRequested = false;

                    foreach (string var in BookRequests)
                    {
                        if (var.Contains(Current_Login[0]) && var.Contains(Title[i]))
                        {
                            alreadyRequested = true;
                            break;
                        }
                    }

                    if (alreadyRequested == true)
                    {
                        Console.WriteLine("------------------------------------------");
                        Console.WriteLine("You already requested this book!");
                        Console.WriteLine("------------------------------------------");
                        Console.ReadKey();
                        continue;
                    }

                    Console.WriteLine("------------------------------------------");
                    Console.WriteLine("Processing Request...");
                    Console.WriteLine("------------------------------------------");

                    Status[i] = "Pending";
                    history = Current_Login[0] +" |" + BookNum[i] + " | [" + Title[i] + "] " + Author[i] + " | STATUS: " + Status[i];
                    BookRequests.Add(Current_Login[0] + " |" + BookNum[i] + " | [" + Title[i] + "] " + Author[i] + " | STATUS: " + Status[i]);

                    BorrowQueue.Enqueue(history);

                    Console.WriteLine(history);
                    Console.WriteLine("Added to Queue!");
                }
                else
                {
                    Console.WriteLine("Book does not exist...");
                }

                Console.ReadKey();
            }

        }
        static void View_Borrow(List<string> BookRequests, List<string> Current_Login, List<string> Availability, List<string> Status)
        {
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("Borrowed Books");
            Console.WriteLine("------------------------------------------");

            bool hasBorrowed = false;

            foreach (string item in BookRequests)
            {
                string[] temp = item.Split('|');

                string user = temp[0].Trim();
                string status = temp[2].Trim();

                if (Current_Login[2] == "Student")
                {
                    if (user == Current_Login[0] && status.Contains("Borrowed"))
                    {
                        Console.WriteLine(item);
                        hasBorrowed = true;
                    }
                }
                else
                {
                    if (status.Contains("Approved"))
                    {
                        Console.WriteLine(item);
                        hasBorrowed = true;
                    }
                }
            }

            if (!hasBorrowed)
            {
                Console.WriteLine("No borrowed books.");
            }

            Console.WriteLine("==========================================");
            Console.WriteLine("Pending Books");
            Console.WriteLine("------------------------------------------");

            bool hasPending = false;

            foreach (string item in BookRequests)
            {
                string[] temp = item.Split('|');

                string user = temp[0].Trim();
                string status = temp[3].Trim();

                if (Current_Login[2] == "Student")
                {
                    if (user == Current_Login[0] && status.Contains("Pending"))
                    {
                        Console.WriteLine(item);
                        hasPending = true;
                    }
                }
                else
                {
                    if (status.Contains("Pending"))
                    {
                        Console.WriteLine(item);
                        hasPending = true;
                    }
                }
            }

            if (!hasPending)
            {
                Console.WriteLine("No pending books.");
            }

            Console.WriteLine("==========================================");
            Console.WriteLine("Press enter to continue...");
            Console.ReadKey();
        }
        static void Return_Books(List<string> BookRequests, List<string> Current_Login, List<string> Title, List<string> Availability)
        {
            bool exit = false;

            while (exit == false)
            {
                string input = "";
                bool exists = false;
                int index = 0;

                Console.Clear();
                Console.WriteLine("==========================================");
                Console.WriteLine("Your Current Books");
                Console.WriteLine("------------------------------------------");
                Console.WriteLine("[X] Exit");
                Console.WriteLine("------------------------------------------");

                foreach (string item in BookRequests)
                {
                    if (Current_Login[2] == "Student")
                    {
                        string[] temp = item.Split('|');

                        if (temp[0].Trim() == Current_Login[0] && temp[3].Trim().Contains("STATUS: Borrowed"))
                        {
                            Console.WriteLine(item);
                        }
                    }
                    else
                    {
                        Console.WriteLine(item);
                    }
                }

                Console.WriteLine("------------------------------------------");
                Console.WriteLine("Please enter the Book ID [ex. 01]");
                input = Console.ReadLine();

                if (input.ToUpper() == "X")
                {
                    exit = true;
                    break;
                }

                for (int i = 0; i < BookRequests.Count; i++)
                {
                    string[] temp = BookRequests[i].Split('|');

                    if (temp[1].Trim() == input)
                    {
                        index = i;
                        exists = true;
                        break;
                    }
                }



                if (exists == true)
                {
                    for (int j = 0; j < Title.Count; j++)
                    {
                        if (input == Title[j])
                        {
                            Availability[j] = "Available";
                        }
                    }

                    BookRequests.RemoveAt(index);

                    Console.WriteLine("Book returned!");
                }
                else
                {
                    Console.WriteLine("Book not found!");
                }

                Console.ReadKey();
            }
        }
        //==================[Librarian Menu Section]======================
        static void Librarian_Menu(List<string> Current_Login, List<string> Title, List<string> Author, List<string> Availability, Queue<string> BorrowQueue, List<string> BookRequests, List<string> BookNum, List<string> Status)
        {
            string input = "";
            bool exit = false;

            while (exit == false)
            {
                Console.Clear();
                Console.WriteLine("==========================================");
                Console.WriteLine("Welcome to the Librarian Menu [" + Current_Login[0] + "]");
                Console.WriteLine("------------------------------------------");
                Console.WriteLine("[1] Add New Books"); // DONE
                Console.WriteLine("[2] View All Books"); //DONE
                Console.WriteLine("[3] View Pending Book Requests"); // DONE
                Console.WriteLine("[4] Process Pending Book Requests");
                Console.WriteLine("[5] Logout"); // DONE
                Console.WriteLine("[X] Exit"); // DONE
                input = Console.ReadLine();

                if (input.ToUpper() == "X") //DONE
                {
                    Console.Clear();
                    Console.WriteLine("==========================================");
                    Console.WriteLine("Exiting Librarian Menu...");
                    Console.WriteLine("Press enter to continue...");
                    Console.WriteLine("==========================================");
                    Console.ReadKey();

                    exit = true;
                }
                else if (input == "1") //DONE
                {
                    Console.Clear();
                    Console.WriteLine("==========================================");
                    Console.WriteLine("Entering Book Adding Menu...");
                    Console.WriteLine("Press enter to continue...");
                    Console.WriteLine("==========================================");
                    Console.ReadKey();

                    New_Books(Title, Author, Availability);
                }
                else if (input == "2") //DONE
                {
                    Console.Clear();
                    Console.WriteLine("==========================================");
                    Console.WriteLine("Entering Book Viewing Menu...");
                    Console.WriteLine("Press enter to continue...");
                    Console.WriteLine("==========================================");
                    Console.ReadKey();

                    Book_Viewing(Current_Login, Title, Author, Availability, BookNum);
                    Console.WriteLine("==========================================");
                    Console.WriteLine("Press enter to continue...");
                    Console.ReadKey();

                }
                else if (input == "3")
                {
                    Console.Clear();
                    Console.WriteLine("==========================================");
                    Console.WriteLine("Entering Queue Viewing Menu...");
                    Console.WriteLine("Press enter to continue...");
                    Console.WriteLine("==========================================");
                    Console.ReadKey();

                    View_Queue(BorrowQueue, BookRequests, Current_Login, Availability);
                }
                else if (input == "4")
                {
                    Console.Clear();
                    Console.WriteLine("==========================================");
                    Console.WriteLine("Entering Processing Menu...");
                    Console.WriteLine("Press enter to continue...");
                    Console.WriteLine("==========================================");
                    Console.ReadKey();

                    Processing_Requests(BorrowQueue, BookRequests, Current_Login, Availability, Title, Status);
                }
                else if (input == "5")
                {
                    Console.Clear();
                    Console.WriteLine("==========================================");
                    Console.WriteLine("Logging off...");
                    Console.WriteLine("Press enter to continue...");
                    Console.WriteLine("==========================================");
                    Console.ReadKey();

                    Logoff(Current_Login);
                    break;
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("==========================================");
                    Console.WriteLine("Invalid input...");
                    Console.WriteLine("Press enter to continue...");
                    Console.WriteLine("==========================================");
                    Console.ReadKey();
                }
            }
        }
        static void New_Books(List<string> Title, List<string> Author, List<string> Availability)
        {
            bool exit = false;
            bool UserTitle_exit = false;

            string new_Title = "";
            string new_Author = "";
            string new_Availability = "";

            while (exit == false)
            {
                Console.Clear();
                Console.WriteLine("==========================================");
                Console.WriteLine("Welcome to the Book Adding Menu");
                Console.WriteLine("------------------------------------------");
                Console.WriteLine("[X] Exit");
                Console.WriteLine("------------------------------------------");
                while (UserTitle_exit == false)
                {
                    bool exists = false;

                    Console.WriteLine("Please enter the [Title] of the book: ");
                    new_Title = Console.ReadLine();

                    if (new_Title.ToUpper() == "X")
                    {
                        exit = true;
                        break;
                    }

                    for (int i = 0; i < Title.Count; i++)
                    {
                        if (new_Title == Title[i])
                        {
                            exists = true;
                            break;
                        }
                    }

                    if (exists == true)
                    {
                        Console.WriteLine("Invalid input. Book already exists. Please try again...");
                    }
                    else
                    {
                        Title.Add(new_Title);
                        UserTitle_exit = true;
                        break;
                    }
                }

                Console.WriteLine("Please enter the [Author] of the book: ");
                new_Author = Console.ReadLine();
                if (new_Author.ToUpper() == "X")
                {
                    exit = true;
                    break;
                }
                Author.Add(new_Author);

                Console.WriteLine("Please enter the [Availability] of the book: ");
                new_Availability = Console.ReadLine();
                if (new_Availability.ToUpper() == "X")
                {
                    exit = true;
                    break;
                }
                Availability.Add(new_Availability);

                exit = true;
            }


        }
        static void View_Queue(Queue<string> BorrowQueue, List<string> BookRequests, List<string> Current_Login, List<string> Availability)
        {
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("Current Queue");
            Console.WriteLine("------------------------------------------");

            if (BorrowQueue.Count <= 0)
            {
                Console.WriteLine("Queue Empty");
                Console.WriteLine("Press enter to continue...");
                Console.WriteLine("------------------------------------------");
                Console.ReadKey();
            }

            foreach (string item in BookRequests)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("==========================================");
            Console.WriteLine("Press enter to continue...");

            Console.ReadKey();
        }
        static void Processing_Requests(Queue<string> BorrowQueue, List<string> BookRequests, List<string> Current_Login, List<string> Availability, List<string> Title, List<string> Status)
        {

            while (BorrowQueue.Count > 0)
            {
                string input = "";

                Console.Clear();
                Console.WriteLine("==========================================");
                Console.WriteLine("Welcome to the Processing Menu");
                Console.WriteLine("------------------------------------------");
                Console.WriteLine("[X] Exit");
                Console.WriteLine("------------------------------------------");

                View_Borrow(BookRequests, Current_Login, Availability, Status);

                while (BorrowQueue.Count > 0)
                {
                    string request = BorrowQueue.Peek();
                    string[] temp = request.Split('|');

                    Console.Clear();
                    Console.WriteLine("------------------------------------------");
                    Console.WriteLine("Processing:");
                    Console.WriteLine(request);
                    Console.WriteLine("[1] Confirm Request");
                    Console.WriteLine("[2] Deny Request");
                    Console.WriteLine("[3] Skip Request");
                    input = Console.ReadLine();

                    if (input.ToUpper() == "X")
                    {
                        break;
                    }

                    if (input == "1")
                    {
                        for (int j = 0; j < Title.Count; j++)
                        {
                            if (temp[1].Trim().Contains(Title[j]))
                            {
                                Availability[j] = "Unavailable";
                            }
                        }

                        for (int i = 0; i < BookRequests.Count; i++)
                        {
                            if (BookRequests[i].Contains(temp[1].Trim()))
                            {
                                BookRequests[i] = BookRequests[i].Replace("Pending", "Borrowed");
                                Status[i] = "Borrowed";
                            }
                        }

                        Console.WriteLine("Request Accepted!");
                        BorrowQueue.Dequeue();

                    }
                    else if (input == "2")
                    {
                        for (int j = 0; j < Title.Count; j++)
                        {
                            if (temp[1].Trim().Contains(Title[j]))
                            {
                                Availability[j] = "Available";
                            }
                        }

                        for (int i = 0; i < BookRequests.Count; i++)
                        {
                            if (BookRequests[i].Contains(temp[1].Trim()))
                            {
                                BookRequests[i] = BookRequests[i].Replace("Pending", "Denied");
                                Status[i] = "Denied";
                            }
                        }

                        Console.WriteLine("Request Denied!");
                        BorrowQueue.Dequeue();

                    }
                    else if (input == "3")
                    {
                        continue;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input...");
                    }

                    Console.ReadKey();
                }
            }
        }
    }
}