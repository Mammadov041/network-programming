
using MailKit.Net.Pop3;
using System.Collections.Concurrent;

Console.WriteLine("POP3 Start ....");
// -------------------------------------------------------
var fromEmail = "j.atamoghlanov98@gmail.com";
var fromPassword = "hbev mhym ruzm crbz";


var host = "pop.gmail.com";
var port = 995;

using var client = new Pop3Client();
client.Connect(host, port, true);
client.Authenticate(fromEmail, fromPassword);

var count = client.Count;
Console.WriteLine(count);



var msg = client.GetMessage(346);

Console.WriteLine(msg.Subject);
Console.WriteLine(msg.TextBody);
Console.WriteLine("--------------------------------------------------\n");













