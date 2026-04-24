using MailKit.Net.Smtp;
using MailKit.Net.Imap;
using MimeKit;
using System.Text;
using MailKit.Search;
using MailKit;


namespace _04_MailKit_IMAP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            string username = "lenailyshun@gmail.com";
            string password = "wilclwhglrlufffu";

            while (true)
            {
                Console.WriteLine("\n1 - Send Mail");
                Console.WriteLine("2 - Read Inbox");
                Console.WriteLine("3 - Show Folders");
                Console.WriteLine("4 - Exit");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        SendMail(username, password);
                        break;

                    case "2":
                        ReadInbox(username, password);
                        break;

                    case "3":
                        ShowFolders(username, password);
                        break;

                    case "4":
                        return;
                }
            }
        }

        static void SendMail(string username, string password)
        {
            Console.Write("To: ");
            string to = Console.ReadLine();

            Console.Write("Subject: ");
            string subject = Console.ReadLine();

            Console.Write("Message: ");
            string text = Console.ReadLine();

            MimeMessage message = new MimeMessage();
            message.From.Add(new MailboxAddress("User", username));
            message.To.Add(new MailboxAddress("Receiver", to));
            message.Subject = subject;
            message.Importance = MessageImportance.High;

            message.Body = new TextPart("plain")
            {
                Text = text
            };

            using (var client = new SmtpClient())
            {
                client.Connect("smtp.gmail.com", 465, MailKit.Security.SecureSocketOptions.SslOnConnect);
                client.Authenticate(username, password);
                client.Send(message);
                client.Disconnect(true);
            }

            Console.WriteLine(" Mail sent!");
        }

        static void ReadInbox(string username, string password)
        {
            using (var client = new ImapClient())
            {
                client.Connect("imap.gmail.com", 993,
                    MailKit.Security.SecureSocketOptions.SslOnConnect);

                client.Authenticate(username, password);

                var inbox = client.Inbox;
                inbox.Open(FolderAccess.ReadOnly);

                var uids = inbox.Search(SearchQuery.All);

                Console.WriteLine($"\n Messages: {uids.Count}");

                foreach (var id in uids.TakeLast(5))
                {
                    var msg = inbox.GetMessage(id);

                    Console.WriteLine("\n---------------------");
                    Console.WriteLine($"From: {msg.From}");
                    Console.WriteLine($"Subject: {msg.Subject}");
                    Console.WriteLine($"Date: {msg.Date}");
                }

                Console.Write("\nEnter message number to read (last 5): ");
                if (int.TryParse(Console.ReadLine(), out int index))
                {
                    var selected = uids.TakeLast(5).ElementAtOrDefault(index);

                    if (selected != null)
                    {
                        var full = inbox.GetMessage(selected);

                        Console.WriteLine("\n===== FULL MESSAGE =====");
                        Console.WriteLine($"From: {full.From}");
                        Console.WriteLine($"To: {full.To}");
                        Console.WriteLine($"Subject: {full.Subject}");
                        Console.WriteLine($"Date: {full.Date}");
                        Console.WriteLine($"Text:\n{full.TextBody}");

                        Console.Write("\nReply? (y/n): ");
                        if (Console.ReadLine() == "y")
                        {
                            ReplyMail(username, password, full);
                        }
                    }
                }

                client.Disconnect(true);
            }
        }

        static void ReplyMail(string username, string password, MimeMessage original)
        {
            Console.Write("Reply text: ");
            string text = Console.ReadLine();

            var reply = new MimeMessage();
            reply.From.Add(new MailboxAddress("User", username));
            reply.To.AddRange(original.From);
            reply.Subject = "Re: " + original.Subject;

            reply.Body = new TextPart("plain")
            {
                Text = text
            };

            using (var client = new SmtpClient())
            {
                client.Connect("smtp.gmail.com", 465, MailKit.Security.SecureSocketOptions.SslOnConnect);
                client.Authenticate(username, password);
                client.Send(reply);
                client.Disconnect(true);
            }

            Console.WriteLine("Reply sent!");
        }

        static void ShowFolders(string username, string password)
        {
            using (var client = new ImapClient())
            {
                client.Connect("imap.gmail.com", 993,
                    MailKit.Security.SecureSocketOptions.SslOnConnect);

                client.Authenticate(username, password);

                Console.WriteLine("\n Folders:");

                foreach (var folder in client.GetFolders(client.PersonalNamespaces[0]))
                {
                    Console.WriteLine(folder.Name);
                }

                client.Disconnect(true);
            }
        }
    }
}