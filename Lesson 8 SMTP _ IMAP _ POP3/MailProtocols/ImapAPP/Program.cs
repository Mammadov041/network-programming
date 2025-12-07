using MailKit;
using MailKit.Net.Imap;
using MailKit.Security;

Console.WriteLine("Imap Start ...");
// -------------------------------------------------------------
var fromEmail = "j.atamoghlanov98@gmail.com";
var fromPassword = "hbev mhym ruzm crbz";


var host = "imap.gmail.com";
var port = 993;


var client = new ImapClient();
client.Connect(host, port, true);
client.Authenticate(fromEmail, fromPassword);


client.Inbox.Open(MailKit.FolderAccess.ReadOnly);
IMailFolder? myMails = client.Inbox;

Console.WriteLine(myMails.Count);


for (int i = 1434; i < 1445; i++)
{
    var message = myMails.GetMessage(i);
    Console.WriteLine(message.Subject);
    Console.WriteLine(message.TextBody);
    Console.WriteLine("-------------------------------------\n");
}










